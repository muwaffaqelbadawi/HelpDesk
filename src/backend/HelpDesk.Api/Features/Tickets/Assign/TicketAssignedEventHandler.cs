using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Assign;

public sealed class TicketAssignedEventHandler(
    ITicketRepository repository,
    ILogger<TicketAssignedEventHandler> logger)
    : IDomainEventHandler<TicketAssignedEvent>
{
    public Task HandleAsync(
        TicketAssignedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(TicketAssignedEventHandler),
            userId);

        return repository.AddToHistory(
            userId: @event.UserId,
            ticketId: @event.TicketId,
            type: TicketHistoryType.Assigned,
            occurredAt: @event.OccurredAt,
            cancellationToken: cancellationToken);
    }
}
