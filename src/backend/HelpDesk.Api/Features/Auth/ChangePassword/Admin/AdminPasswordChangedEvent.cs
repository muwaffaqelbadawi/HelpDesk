using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed record AdminPasswordChangedEvent(
    ApplicationUser User,
    DateTimeOffset OccurredAt) : IDomainEvent;
