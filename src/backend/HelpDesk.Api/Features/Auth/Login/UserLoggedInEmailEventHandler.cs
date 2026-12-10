using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Login;

public sealed class UserLoggedInEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserReader userReader,
    ITimeZoneService timeZoneService,
    ILogger<UserLoggedInEmailEventHandler> logger)
        : IDomainEventHandler<LoginEvent>
{
    public async Task HandleAsync(
        LoginEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(UserLoggedInEmailEventHandler),
            userId);

        var timeZone = await userReader.GetTimeZoneNameAsync(
            userId,
            cancellationToken);

        var time = timeZoneService.Convert(
            userId,
            @event.OccurredAt,
            timeZone);

        // Send login email
        await queueEmailService.LoginEmail(
            userId: userId,
            userName: @event.UserName,
            recipientEmail: @event.Email,
            ipAddress: @event.IpAddress,
            browser: @event.Browser,
            changePasswordLink: @event.ChangePasswordLink,
            cancellationToken: cancellationToken);

        // Consider changing the log
        logger.LogInformation("Login email for user {user} queued successfully.",
            userId);
    }
}
