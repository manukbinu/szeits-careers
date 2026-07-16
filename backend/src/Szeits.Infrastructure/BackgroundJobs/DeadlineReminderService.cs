using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Notifications;
using Szeits.Domain.Enums;

namespace Szeits.Infrastructure.BackgroundJobs;

/// <summary>First BackgroundService in the codebase. Periodically notifies each task's assignee
/// when their task is due today or overdue. Dedups against the existing Notifications table
/// (one DeadlineReminder per task per day, keyed by LinkUrl) rather than a new schema column.</summary>
public class DeadlineReminderService(
    IServiceScopeFactory scopeFactory,
    IOptions<DeadlineReminderSettings> settings,
    TimeProvider timeProvider,
    ILogger<DeadlineReminderService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, settings.Value.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);

        do
        {
            try
            {
                await SendRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                // A failed tick must not kill the hosted service — log and retry next interval.
                logger.LogError(ex, "DeadlineReminderService tick failed.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task SendRemindersAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var startOfToday = today.ToDateTime(TimeOnly.MinValue);

        var allTasks = await unitOfWork.Tasks.GetAllWithDetailsAsync(
            projectId: null, status: null, assignedToEmployeeId: null, cancellationToken);
        var dueTasks = allTasks.Where(t =>
            t.Status != TaskItemStatus.Completed && t.DueDate is not null && t.DueDate <= today);

        foreach (var task in dueTasks)
        {
            var linkUrl = $"/tasks/{task.Id}";
            var recipientUserId = task.AssignedToEmployee.UserId;

            var alreadySentToday = await unitOfWork.Notifications.AnyAsync(
                n => n.RecipientUserId == recipientUserId
                     && n.Type == NotificationType.DeadlineReminder
                     && n.LinkUrl == linkUrl
                     && n.CreatedAt >= startOfToday,
                cancellationToken);
            if (alreadySentToday) continue;

            var overdue = task.DueDate < today;
            await notificationService.CreateAsync(
                recipientUserId,
                NotificationType.DeadlineReminder,
                overdue ? "Task overdue" : "Task due today",
                $"\"{task.Title}\" {(overdue ? "was due" : "is due")} {task.DueDate:yyyy-MM-dd}.",
                linkUrl,
                cancellationToken);
        }
    }
}
