using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.SystemAccounts.Superadmin;

public sealed record SuperadminCreatedEvent(
    Guid UserId,
    string UserName,
    string Email,
    string TempPassword,
    string ChangePasswordLink,
    DateTimeOffset OccurredAt) : IDomainEvent;
