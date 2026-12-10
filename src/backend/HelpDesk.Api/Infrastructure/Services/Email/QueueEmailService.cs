using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.Email;

public sealed class QueueEmailService(IBackgroundTaskQueue taskQueue) : IQueueEmailService
{
    public async Task TestEmail(
        Guid userId,
        string recipientEmail,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.SendTestEmailAsync(
                userId: userId,
                recipientEmail: recipientEmail,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task ResetPasswordEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string resetLink,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.SendPasswordResetLinkAsync(
                userId: userId,
                userName: userName,
                recipientEmail: recipientEmail,
                resetLink: resetLink,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task WelcomeEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string resetPasswordLink,
        string linkExpiration,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.SendWelcomeEmailAsync(
                userId: userId,
                userName: userName,
                recipientEmail: recipientEmail,
                tempPassword: tempPassword,
                resetPasswordLink: resetPasswordLink,
                linkExpiration: linkExpiration,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task SuperadminWelcomeEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string tempPassword,
        string changePasswordLink,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.SendSuperadminWelcomeEmailAsync(
                userId: userId,
                userName: userName,
                recipientEmail: recipientEmail,
                tempPassword: tempPassword,
                changePasswordLink: changePasswordLink,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task LoginEmail(
        Guid userId,
        string userName,
        string recipientEmail,
        string ipAddress,
        string browser,
        string changePasswordLink,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.SendLoginEmailAsync(
                userId: userId,
                userName: userName,
                recipientEmail: recipientEmail,
                ipAddress: ipAddress,
                browser: browser,
                changePasswordLink: changePasswordLink,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task PasswordResetSuccessfullyEmail(
        Guid userId,
        string userName,
        string resetTime,
        string recipientEmail,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.PasswordResetSuccessfullyEmailAsync(
                userId: userId,
                userName: userName,
                resetTime: resetTime,
                recipientEmail: recipientEmail,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public async Task PasswordChangedEmail(
        Guid userId,
        string userName,
        string changedPasswordTime,
        string recipientEmail,
        CancellationToken cancellationToken)
    {
        await taskQueue.QueueBackgroundWorkItemAsync(async (services, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var emailSender = services.GetRequiredService<IEmailService>();

            await emailSender.PasswordChangedEmailAsync(
                userId: userId,
                userName: userName,
                changedPasswordTime: changedPasswordTime,
                recipientEmail: recipientEmail,
                cancellationToken: cancellationToken);
        }, cancellationToken);
    }
}
