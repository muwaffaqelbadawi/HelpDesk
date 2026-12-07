using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Customer;

public sealed record CustomerPasswordChangedEvent(
    ApplicationUser User,
    DateTimeOffset OccurredAt) : IDomainEvent;
