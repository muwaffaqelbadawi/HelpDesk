using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Branches.Set;

public sealed record BranchSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
