using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.SystemAccounts.Superadmin;

public sealed class SuperadminHandlerEmailEventHandler(
    IQueueEmailService queueEmailService,
    ILogger<SuperadminHandlerEmailEventHandler> logger)
        : IDomainEventHandler<SuperadminCreatedEvent>
{
    public async Task HandleAsync(
        SuperadminCreatedEvent @event,
        CancellationToken cancellationToken)
    {
        // In the production environment for Superadmin Prefer controlled
        // bootstrap/provisioning process SSO

        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(SuperadminHandlerEmailEventHandler),
            userId);

        await queueEmailService.SuperadminWelcomeEmail(
            userId: userId,
            userName: @event.UserName,
            recipientEmail: @event.Email,
            tempPassword: @event.TempPassword,
            changePasswordLink: @event.ChangePasswordLink,
            cancellationToken: cancellationToken);

        logger.LogInformation("Superadmin welcome email for user {user} queued successfully.",
            userId);
    }
}
