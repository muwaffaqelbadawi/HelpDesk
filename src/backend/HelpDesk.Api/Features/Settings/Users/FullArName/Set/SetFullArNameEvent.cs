using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public sealed record SetFullArNameEvent(
    ApplicationUser User,
    DateTimeOffset OccurredAt) : IDomainEvent;
