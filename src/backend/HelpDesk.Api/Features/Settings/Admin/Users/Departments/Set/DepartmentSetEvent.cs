using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Departments.Set;

public sealed record DepartmentSetEvent(
    DateTimeOffset OccurredAt) : IDomainEvent;
