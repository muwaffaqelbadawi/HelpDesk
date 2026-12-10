using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Logout.All;

public sealed record LogoutAllEvent(
    Guid SessionId,
    DateTimeOffset OccurredAt) : IDomainEvent;
