using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Create;

public sealed class UserAccountCreatedEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserReader userReader,
    ITimeZoneService timeZoneService,
    ILogger<UserAccountCreatedEmailEventHandler> logger)
        : IDomainEventHandler<UserAccountCreatedEvent>
{
    public async Task HandleAsync(
        UserAccountCreatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(UserAccountCreatedEmailEventHandler),
            userId);

        var timeZone = await userReader.GetTimeZoneNameAsync(
            userId,
            cancellationToken);

        var time = timeZoneService.Convert(
            userId,
            @event.OccurredAt,
            timeZone);

        await queueEmailService.WelcomeEmail(
            userId: userId,
            userName: @event.UserName,
            recipientEmail: @event.Email,
            tempPassword: @event.TempPassword,
            resetPasswordLink: @event.ChangePasswordLink,
            linkExpiration: @event.ChangePasswordLinkExpiresAt,
            cancellationToken: cancellationToken);

        logger.LogInformation("Welcome email for user {UserId} queued successfully.",
            userId);
    }
}
