using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Sectors.Set;

public sealed record SectorSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
