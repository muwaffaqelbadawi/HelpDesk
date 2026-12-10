using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Roles.Assign;

public sealed record RoleAssignedEvent(
    Guid RoleId,
    DateTimeOffset OccurredAt) : IDomainEvent;
