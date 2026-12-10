using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Update;

public sealed record UserAccountUpdatedEvent(
    Guid UserId,
    DateTimeOffset OccurredAt) : IDomainEvent;
