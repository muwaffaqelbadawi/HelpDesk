using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Languages.Set;

public sealed record UserLanguageSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
