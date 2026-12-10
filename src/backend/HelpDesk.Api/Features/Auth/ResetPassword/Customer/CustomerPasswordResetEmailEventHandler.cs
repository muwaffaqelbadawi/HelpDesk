using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed class CustomerPasswordResetEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserReader userReader,
    ITimeZoneService timeZoneService,
    ILogger<CustomerPasswordResetEmailEventHandler> logger)
        : IDomainEventHandler<CustomerPasswordResetEvent>
{
    public async Task HandleAsync(
        CustomerPasswordResetEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(CustomerPasswordResetEmailEventHandler),
            userId);

        var timeZone = await userReader.GetTimeZoneNameAsync(
            userId,
            cancellationToken);

        var time = timeZoneService.Convert(
            userId,
            @event.OccurredAt,
            timeZone);

        await queueEmailService.PasswordResetSuccessfullyEmail(
            userId: userId,
            userName: @event.UserName,
            resetTime: time,
            recipientEmail: @event.Email,
            cancellationToken: cancellationToken);

        logger.LogInformation("Login email for user {user} queued successfully.",
            userId);
    }
}
