using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ForgotPassword;

public sealed record PasswordForgottenEvent(
    Guid UserId,
    string UserName,
    string Email,
    string ResetLink,
    DateTimeOffset OccurredAt) : IDomainEvent;
