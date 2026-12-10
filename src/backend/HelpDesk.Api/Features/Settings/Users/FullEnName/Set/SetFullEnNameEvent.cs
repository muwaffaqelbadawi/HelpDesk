using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Set;

public sealed record SetFullEnNameEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
