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
/// actually send. Until then, SendAsync logs and no-ops rather than throwing, so the rest of
/// the app (registration, task assignment, etc) keeps working in dev.</summary>
public class MailKitEmailService(IOptions<SmtpSettings> smtpOptions, ILogger<MailKitEmailService> logger) : IEmailService
{
    private readonly SmtpSettings _settings = smtpOptions.Value;

    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host))
        {
            logger.LogWarning("Smtp:Host is not configured — skipping email send to {ToEmail} (\"{Subject}\")", toEmail, subject);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        var socketOptions = _settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
        await client.ConnectAsync(_settings.Host, _settings.Port, socketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(_settings.User))
            await client.AuthenticateAsync(_settings.User, _settings.Password ?? string.Empty, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
