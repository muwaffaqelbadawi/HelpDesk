using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Create;

public sealed record TicketCreatedEvent(
    Guid UserId,
    Guid TicketId,
    DateTimeOffset OccurredAt) : IDomainEvent;
