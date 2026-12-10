using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Update;

public sealed class UserAccountUpdatedEventHandler(
    IUserRepository repository,
    ILogger<UserAccountUpdatedEventHandler> logger)
    : IDomainEventHandler<UserAccountUpdatedEvent>
{
    public Task HandleAsync(
        UserAccountUpdatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(UserAccountUpdatedEventHandler),
            userId);

        return repository.AddToHistory(
           userId: userId,
           type: UserHistoryType.Updated,
           occurredAt: @event.OccurredAt,
           cancellationToken: cancellationToken);
    }
}
