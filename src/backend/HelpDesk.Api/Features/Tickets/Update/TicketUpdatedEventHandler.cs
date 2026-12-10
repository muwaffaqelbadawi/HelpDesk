using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Update;

public sealed class TicketUpdatedEventHandler(
    ITicketRepository repository,
    ILogger<TicketUpdatedEventHandler> logger)
    : IDomainEventHandler<TicketUpdatedEvent>
{
    public Task HandleAsync(
        TicketUpdatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(TicketUpdatedEventHandler),
            userId);

        return repository.AddToHistory(
            userId: @event.UserId,
            ticketId: @event.TicketId,
            type: TicketHistoryType.Updated,
            occurredAt: @event.OccurredAt,
            cancellationToken: cancellationToken);
    }
}
