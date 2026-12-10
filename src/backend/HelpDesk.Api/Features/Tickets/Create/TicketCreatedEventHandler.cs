using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Create;

public sealed class TicketCreatedEventHandler(
    ITicketRepository repository,
    ILogger<TicketCreatedEventHandler> logger)
        : IDomainEventHandler<TicketCreatedEvent>
{
    public Task HandleAsync(
        TicketCreatedEvent @event,
        CancellationToken cancellationToken)
    {
        var userId = @event.UserId;

        logger.LogInformation("{handler}: Handling login event for user {UserId}",
            nameof(TicketCreatedEventHandler),
            userId);

        return repository.AddToHistory(
            userId: userId,
            ticketId: @event.TicketId,
            type: TicketHistoryType.Created,
            occurredAt: @event.OccurredAt,
            cancellationToken: cancellationToken);
    }
}
