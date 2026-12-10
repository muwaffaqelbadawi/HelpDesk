using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.UpdateMy;

public sealed class MyAccountUpdatedEventHandler(
    IUserRepository repository,
    ILogger<MyAccountUpdatedEventHandler> logger)
    : IDomainEventHandler<MyAccountUpdatedEvent>
{
    public Task HandleAsync(
        MyAccountUpdatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(MyAccountUpdatedEventHandler),
            userId);

        return repository.AddToHistory(
            userId: userId,
            type: UserHistoryType.Updated,
            occurredAt: @event.OccurredAt,
            cancellationToken: cancellationToken);
    }
}
