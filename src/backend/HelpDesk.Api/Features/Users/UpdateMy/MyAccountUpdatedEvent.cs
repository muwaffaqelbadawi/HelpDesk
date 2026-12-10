using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.UpdateMy;

public sealed record MyAccountUpdatedEvent(
    Guid UserId,
    DateTimeOffset OccurredAt) : IDomainEvent;
