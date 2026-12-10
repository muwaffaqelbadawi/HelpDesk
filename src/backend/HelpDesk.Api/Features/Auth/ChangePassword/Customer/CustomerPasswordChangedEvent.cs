using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Customer;

public sealed record CustomerPasswordChangedEvent(
    Guid UserId,
    string UserName,
    string Email,
    DateTimeOffset OccurredAt) : IDomainEvent;
