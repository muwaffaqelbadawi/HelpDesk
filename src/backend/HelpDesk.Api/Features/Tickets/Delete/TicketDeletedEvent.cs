using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Delete;

public sealed record TicketDeletedEvent(
    Guid UserId,
    Guid TicketId,
    DateTimeOffset OccurredAt) : IDomainEvent;
