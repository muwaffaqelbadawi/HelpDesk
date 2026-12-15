namespace HelpDesk.Features.Auth.Roles.Assign;

public sealed record AssignRoleCommand(
    Guid UserId,
    Guid RoleId);
