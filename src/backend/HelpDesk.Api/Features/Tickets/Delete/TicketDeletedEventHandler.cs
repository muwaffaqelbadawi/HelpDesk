using HelpDesk.Features.Tickets.Create;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Delete;

public sealed class TicketDeletedEventHandler(
    ITicketRepository repository,
    ILogger<TicketDeletedEventHandler> logger)
    : IDomainEventHandler<TicketDeletedEvent>
{
    public Task HandleAsync(
        TicketDeletedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(TicketCreatedEventHandler),
            userId);

        return repository.AddToHistory(
            userId: @event.UserId,
            ticketId: @event.TicketId,
            type: TicketHistoryType.Deleted,
            occurredAt: @event.OccurredAt,
            cancellationToken: cancellationToken);
    }
}
