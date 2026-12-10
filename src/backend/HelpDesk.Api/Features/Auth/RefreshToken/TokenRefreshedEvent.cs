using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.RefreshToken;

public sealed record TokenRefreshedEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
