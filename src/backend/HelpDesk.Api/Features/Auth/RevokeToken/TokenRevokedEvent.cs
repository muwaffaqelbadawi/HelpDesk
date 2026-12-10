using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.RevokeToken;

public sealed record TokenRevokedEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
