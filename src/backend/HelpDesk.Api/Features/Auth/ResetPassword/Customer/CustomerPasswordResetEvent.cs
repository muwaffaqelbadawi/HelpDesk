using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed record CustomerPasswordResetEvent(
    Guid UserId,
    string UserName,
    string Email,
    DateTimeOffset OccurredAt) : IDomainEvent;
