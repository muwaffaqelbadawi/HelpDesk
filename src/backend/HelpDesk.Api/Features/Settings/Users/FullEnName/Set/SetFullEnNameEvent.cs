using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Set;

public sealed record SetFullEnNameEvent(
    ApplicationUser User,
    DateTimeOffset OccurredAt) : IDomainEvent;
