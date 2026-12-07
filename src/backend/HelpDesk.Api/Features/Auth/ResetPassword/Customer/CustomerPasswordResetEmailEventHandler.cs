using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed class CustomerPasswordResetEmailEventHandler(
    IQueueEmailService queueEmailService,
    IUserContext userContext,
    ILogger<CustomerPasswordResetEmailEventHandler> logger)
        : IDomainEventHandler<CustomerPasswordResetEvent>
{
    public async Task HandleAsync(
        CustomerPasswordResetEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.User.Id;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(CustomerPasswordResetEmailEventHandler),
            userId);

        var userName = @event.User.UserName;
        var email = @event.User.Email;

        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidUserName"] = ["The entered username is invalid."]
                });
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidEmail"] = ["The entered email is invalid."]
                });
        }

        await queueEmailService.PasswordResetSuccessfullyEmail(
            userId: userId,
            userName: userName,
            resetTime: @event.OccurredAt.ToString("dd MMM yyyy, hh:mm tt zzz"),
            recipientEmail: email,
            traceId: userContext.TraceId,
            correlationId: userContext.CorrelationId,
            cancellationToken: cancellationToken);

        logger.LogInformation("Login email for user {user} queued successfully.",
            userId);
    }
}
