namespace HelpDesk.Features.Settings.Admin.Users.Departments.Set;

public sealed record SetDepartmentCommand(
    Guid UserId,
    Guid DepartmentId);
