using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed record AdminPasswordChangedEvent(
    Guid UserId,
    string UserName,
    string Email,
    DateTimeOffset OccurredAt) : IDomainEvent;
