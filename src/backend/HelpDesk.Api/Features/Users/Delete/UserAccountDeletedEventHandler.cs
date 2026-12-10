using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Delete;

public sealed class UserAccountDeletedEventHandler(
    IUserRepository repository,
    ILogger<UserAccountDeletedEventHandler> logger)
    : IDomainEventHandler<UserAccountDeletedEvent>
{
    public Task HandleAsync(
        UserAccountDeletedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(UserAccountDeletedEventHandler),
            userId);

        return repository.AddToHistory(
           userId: userId,
           type: UserHistoryType.Deleted,
           occurredAt: @event.OccurredAt,
           cancellationToken: cancellationToken);
    }
}
