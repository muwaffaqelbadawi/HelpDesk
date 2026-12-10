using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Create;

public sealed record UserAccountCreatedEvent(
    Guid UserId,
    string UserName,
    string Email,
    string TempPassword,
    string ResetPasswordLink,
    string LinkExpiration,
    DateTimeOffset OccurredAt) : IDomainEvent;
