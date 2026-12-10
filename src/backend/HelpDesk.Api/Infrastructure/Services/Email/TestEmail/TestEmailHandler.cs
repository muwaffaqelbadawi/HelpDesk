using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.Email.TestEmail;

public sealed class TestEmailHandler(
    IQueueEmailService queueEmailService,
    ILogger<TestEmailHandler> logger)
        : ICommandHandler<TestEmailCommand>
{
    public async Task HandleAsync(
        TestEmailCommand command,
        CancellationToken cancellationToken)
    {
        // For testing purposes, we can generate a new userId for each test email sent.
        // In a real-world scenario, you might want to use an existing userId.

        var userId = Guid.NewGuid();

        await queueEmailService.TestEmail(
            userId: userId,
            recipientEmail: command.RecipientEmail,
            cancellationToken: cancellationToken);

        logger.LogInformation("Test email for user {user} queued successfully.",
            userId);
    }
}
