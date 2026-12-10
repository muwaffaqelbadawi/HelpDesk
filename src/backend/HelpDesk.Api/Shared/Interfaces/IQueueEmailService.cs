namespace HelpDesk.Shared.Interfaces;

public interface IQueueEmailService
{
    Task TestEmail(
        Guid userId,
        string recipientEmail,
        CancellationToken cancellationToken);

    Task ResetPasswordEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetLink,
        CancellationToken cancellationToken);

    Task WelcomeEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string resetPasswordLink,
        string linkExpiration,
        CancellationToken cancellationToken);

    Task SuperadminWelcomeEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string changePasswordLink,
        CancellationToken cancellationToken);

    Task LoginEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string ipAddress,
        string browser,
        string changePasswordLink,
        CancellationToken cancellationToken);

    Task PasswordResetSuccessfullyEmail(
        Guid userId,
        string userName,
        string resetTime,
        string recipientEmail,
        CancellationToken cancellationToken);

    Task PasswordChangedEmail(
        Guid userId,
        string userName,
        string changedPasswordTime,
        string recipientEmail,
        CancellationToken cancellationToken);
}
