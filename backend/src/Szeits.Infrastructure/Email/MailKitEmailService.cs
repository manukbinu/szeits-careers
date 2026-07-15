using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Email;

/// <summary>Fully config-driven SMTP sender — works with any provider (SendGrid, AWS SES,
/// Gmail app-password, Mailtrap for dev, etc). No provider is configured out of the box; set
/// Smtp:Host/Port/User/Password/FromAddress via appsettings or user-secrets before emails will
/// actually send. Until then, SendAsync logs the would-be email (including the action link, so
/// verification/reset/set-password links are still usable by copying them out of the console/
/// log file during local dev) and no-ops rather than throwing.</summary>
public class MailKitEmailService(
    IOptions<SmtpSettings> smtpOptions,
    IOptions<AppUrlSettings> appUrlOptions,
    ILogger<MailKitEmailService> logger) : IEmailService
{
    private readonly SmtpSettings _smtpSettings = smtpOptions.Value;
    private readonly string _frontendBaseUrl = appUrlOptions.Value.FrontendBaseUrl.TrimEnd('/');

    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_smtpSettings.Host))
        {
            logger.LogWarning(
                "Smtp:Host is not configured — email not sent. To: {ToEmail} | Subject: {Subject}\n{HtmlBody}",
                toEmail, subject, htmlBody);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromAddress));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        var socketOptions = _smtpSettings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
        await client.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, socketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(_smtpSettings.User))
            await client.AuthenticateAsync(_smtpSettings.User, _smtpSettings.Password ?? string.Empty, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    public Task SendVerificationEmailAsync(string toEmail, string firstName, string verificationToken, CancellationToken cancellationToken = default)
    {
        var actionUrl = $"{_frontendBaseUrl}/auth/verify-email?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(verificationToken)}";
        var body = RenderTemplate("verify-email.html", new Dictionary<string, string>
        {
            ["FirstName"] = firstName,
            ["ActionUrl"] = actionUrl,
        });
        return SendAsync(toEmail, "Verify your Szeits account", body, cancellationToken);
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string firstName, string resetToken, CancellationToken cancellationToken = default)
    {
        var actionUrl = $"{_frontendBaseUrl}/auth/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(resetToken)}";
        var body = RenderTemplate("reset-password.html", new Dictionary<string, string>
        {
            ["FirstName"] = firstName,
            ["ActionUrl"] = actionUrl,
        });
        return SendAsync(toEmail, "Reset your Szeits password", body, cancellationToken);
    }

    public Task SendWelcomeStaffEmailAsync(string toEmail, string firstName, string role, string setPasswordToken, CancellationToken cancellationToken = default)
    {
        var actionUrl = $"{_frontendBaseUrl}/auth/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(setPasswordToken)}";
        var body = RenderTemplate("welcome-staff.html", new Dictionary<string, string>
        {
            ["FirstName"] = firstName,
            ["Role"] = role,
            ["ActionUrl"] = actionUrl,
        });
        return SendAsync(toEmail, "Welcome to Szeits — set your password", body, cancellationToken);
    }

    private static string RenderTemplate(string templateFileName, IReadOnlyDictionary<string, string> placeholders)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Email", "Templates", templateFileName);
        var template = File.ReadAllText(path);

        foreach (var (key, value) in placeholders)
            template = template.Replace($"{{{{{key}}}}}", value);

        return template;
    }
}
