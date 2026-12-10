using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed class AdminPasswordChangedEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserReader userReader,
    ITimeZoneService timeZoneService,
    ILogger<AdminPasswordChangedEmailEventHandler> logger)
        : IDomainEventHandler<AdminPasswordChangedEvent>
{
    public async Task HandleAsync(
        AdminPasswordChangedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling password changed event for user {UserId}",
            nameof(AdminPasswordChangedEmailEventHandler),
            userId);

        var timeZone = await userReader.GetTimeZoneNameAsync(
            userId,
            cancellationToken);

        var time = timeZoneService.Convert(
            userId,
            @event.OccurredAt,
            timeZone);

        await queueEmailService.PasswordChangedEmail(
            userId: userId,
            userName: @event.UserName,
            changedPasswordTime: time,
            recipientEmail: @event.Email,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "Password changed email for user {UserId} was queued successfully.",
            userId);
    }
}
