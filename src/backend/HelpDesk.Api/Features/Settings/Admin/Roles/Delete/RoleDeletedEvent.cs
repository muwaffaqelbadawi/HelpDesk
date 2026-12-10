using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Roles.Delete;

public sealed record RoleDeletedEvent(
    Guid RoleId,
    DateTimeOffset OccurredAt) : IDomainEvent;
