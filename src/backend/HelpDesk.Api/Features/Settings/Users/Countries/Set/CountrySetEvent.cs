using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Countries.Set;

public sealed record CountrySetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
