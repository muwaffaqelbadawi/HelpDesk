using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Companies.Set;

public sealed record CompanySetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
