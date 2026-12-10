using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Create;

public sealed class UserAccountCreatedEventHandler(
    IUserRepository repository,
    ILogger<UserAccountCreatedEventHandler> logger)
    : IDomainEventHandler<UserAccountCreatedEvent>
{
    public Task HandleAsync(
        UserAccountCreatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(UserAccountCreatedEventHandler),
            userId);

        return repository.AddToHistory(
           userId: userId,
           type: UserHistoryType.Created,
           occurredAt: @event.OccurredAt,
           cancellationToken: cancellationToken);
    }
}
