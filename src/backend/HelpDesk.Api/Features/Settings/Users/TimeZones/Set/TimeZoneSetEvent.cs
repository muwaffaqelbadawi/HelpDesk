using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.TimeZones.Set;

public sealed record TimeZoneSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
