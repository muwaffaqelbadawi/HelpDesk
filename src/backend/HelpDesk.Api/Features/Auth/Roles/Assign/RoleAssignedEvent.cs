using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Roles.Assign;

public sealed record RoleAssignedEvent(
    Guid RoleId,
    DateTimeOffset OccurredAt) : IDomainEvent;
