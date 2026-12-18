namespace HelpDesk.Features.Settings.Admin.Tickets.Department.Set;

public sealed record SetTicketDepartmentCommand(
    Guid UserId,
    Guid DepartmentId);
