using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Admin;

public sealed record AdminPasswordResetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
