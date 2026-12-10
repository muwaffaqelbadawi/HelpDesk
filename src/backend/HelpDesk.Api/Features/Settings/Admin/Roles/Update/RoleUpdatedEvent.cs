using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Roles.Update;

public sealed record RoleUpdatedEvent(
    Guid RoleId,
    DateTimeOffset OccurredAt) : IDomainEvent;
