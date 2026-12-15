using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Roles.Update;

public sealed record RoleUpdatedEvent(
    Guid RoleId,
    DateTimeOffset OccurredAt) : IDomainEvent;
