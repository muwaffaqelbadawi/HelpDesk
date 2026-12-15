using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Auth.Roles.Assign;

public sealed record AssignRoleResponse(
    UserAccountData UserAccountData);