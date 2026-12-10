using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.UserSession.TerminateAll;

public sealed record TerminateAllUserSessionsEvent(
    Guid SessionId,
    DateTimeOffset OccurredAt) : IDomainEvent;
