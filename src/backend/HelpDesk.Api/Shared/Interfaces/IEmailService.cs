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
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task SendSuperadminWelcomeEmailAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string changePasswordLink,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task SendConfirmationLinkAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string confirmationLink,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task SendPasswordResetLinkAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetLink,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task SendPasswordResetCodeAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetCode,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task SendTestEmailAsync(
        Guid userId,
        string recipientEmail,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);


    Task SendLoginEmailAsync(
        Guid userId,
        string userName,
        string recipientEmail,
        string ipAddress,
        string browser,
        string changePasswordLink,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task PasswordResetSuccessfullyEmailAsync(
        Guid userId,
        string userName,
        string resetTime,
        string recipientEmail,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);

    Task PasswordChangedEmailAsync(
        Guid userId,
        string userName,
        string changedPasswordTime,
        string recipientEmail,
        string traceId,
        string correlationId,
        CancellationToken cancellationToken);
}
