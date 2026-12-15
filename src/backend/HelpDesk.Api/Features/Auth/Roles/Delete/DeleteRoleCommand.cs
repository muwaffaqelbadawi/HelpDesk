namespace HelpDesk.Features.Auth.Roles.Delete;

public sealed record DeleteRoleCommand(
    Guid UserId,
    Guid RoleId);
