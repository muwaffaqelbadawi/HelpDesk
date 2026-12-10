using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Set;

public sealed record TicketStatusSetEvent(
    Guid UpdaterId,
    Guid TicketId,
    string? PreviousStatus,
    string NewStatus,
    DateTimeOffset OccurredAt) : IDomainEvent;
