using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Languages.Set;

public sealed record PreferredLanguageSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
