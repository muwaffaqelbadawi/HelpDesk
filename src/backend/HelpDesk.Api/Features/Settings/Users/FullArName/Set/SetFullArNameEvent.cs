using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public sealed record SetFullArNameEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
