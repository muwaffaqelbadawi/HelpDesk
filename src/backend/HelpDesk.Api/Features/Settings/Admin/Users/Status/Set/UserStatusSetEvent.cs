using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Status.Set;

public sealed record UserStatusSetEvent(
    Guid UpdaterId,
    Guid UserId,
    string? PreviousStatus,
    string NewStatus,
    DateTimeOffset OccurredAt) : IDomainEvent;
