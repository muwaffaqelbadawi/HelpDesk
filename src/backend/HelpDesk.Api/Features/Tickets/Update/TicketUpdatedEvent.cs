using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Update;

public sealed record TicketUpdatedEvent(
    Guid UserId,
    Guid TicketId,
    DateTimeOffset OccurredAt) : IDomainEvent;
