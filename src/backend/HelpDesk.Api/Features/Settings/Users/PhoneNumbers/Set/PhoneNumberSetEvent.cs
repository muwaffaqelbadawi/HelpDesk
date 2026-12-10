using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.PhoneNumbers.Set;

public sealed record PhoneNumberSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
