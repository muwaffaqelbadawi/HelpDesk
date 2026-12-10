namespace HelpDesk.Shared.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string resetPasswordLink,
        string linkExpiration,
        CancellationToken cancellationToken);

    Task SendSuperadminWelcomeEmailAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string changePasswordLink,
        CancellationToken cancellationToken);

    Task SendConfirmationLinkAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string confirmationLink,
        CancellationToken cancellationToken);

    Task SendPasswordResetLinkAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetLink,
        CancellationToken cancellationToken);

    Task SendPasswordResetCodeAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetCode,
        CancellationToken cancellationToken);

    Task SendTestEmailAsync(
        Guid userId,
        string recipientEmail,
        CancellationToken cancellationToken);


    Task SendLoginEmailAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string ipAddress,
        string browser,
        string changePasswordLink,
        CancellationToken cancellationToken);

    Task PasswordResetSuccessfullyEmailAsync(
        Guid userId,
        string userName,
        string resetTime,
        string recipientEmail,
        CancellationToken cancellationToken);

    Task PasswordChangedEmailAsync(
        Guid userId,
        string userName,
        string changedPasswordTime,
        string recipientEmail,
        CancellationToken cancellationToken);
}
