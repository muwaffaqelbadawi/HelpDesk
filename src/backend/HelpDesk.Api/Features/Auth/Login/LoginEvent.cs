using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Login;

public sealed record LoginEvent(
    Guid UserId,
    string UserName,
    string Email,
    string IpAddress,
    string Browser,
    string ChangePasswordLink,
    DateTimeOffset OccurredAt) : IDomainEvent;
