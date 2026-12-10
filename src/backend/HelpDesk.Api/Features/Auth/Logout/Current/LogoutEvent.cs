using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Logout.Current;

public sealed record LogoutEvent(
    Guid SessionId,
    DateTimeOffset OccurredAt) : IDomainEvent;
