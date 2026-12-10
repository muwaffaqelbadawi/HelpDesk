using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Delete;

public sealed record UserAccountDeletedEvent(
    Guid UserId,
    DateTimeOffset OccurredAt) : IDomainEvent;
