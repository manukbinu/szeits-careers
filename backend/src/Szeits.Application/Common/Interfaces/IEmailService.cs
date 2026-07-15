namespace Szeits.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);

    Task SendVerificationEmailAsync(string toEmail, string firstName, string verificationLink, CancellationToken cancellationToken = default);

    Task SendPasswordResetEmailAsync(string toEmail, string firstName, string resetLink, CancellationToken cancellationToken = default);

    Task SendWelcomeStaffEmailAsync(string toEmail, string firstName, string role, string setPasswordLink, CancellationToken cancellationToken = default);
}
