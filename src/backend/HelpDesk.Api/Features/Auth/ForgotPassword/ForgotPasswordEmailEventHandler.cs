using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserReader userReader,
    ITimeZoneService timeZoneService,
    ILogger<ForgotPasswordEmailEventHandler> logger)
        : IDomainEventHandler<PasswordForgottenEvent>
{
    public async Task HandleAsync(
        PasswordForgottenEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(ForgotPasswordEmailEventHandler),
            userId);

        var timeZone = await userReader.GetTimeZoneNameAsync(
            userId,
            cancellationToken);

        var time = timeZoneService.Convert(
            userId,
            @event.OccurredAt,
            timeZone);

        await queueEmailService.ResetPasswordEmail(
            userId: userId,
            userName: @event.UserName,
            recipientEmail: @event.Email,
            resetLink: @event.ResetLink,
            cancellationToken: cancellationToken);

        logger.LogInformation("Password reset email for user {UserId} queued successfully.",
            userId);
    }
}
