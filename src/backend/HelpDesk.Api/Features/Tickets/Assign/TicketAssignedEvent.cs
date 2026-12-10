using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Assign;

public sealed record TicketAssignedEvent(
    Guid UserId,
    Guid TicketId,
    DateTimeOffset OccurredAt) : IDomainEvent;
