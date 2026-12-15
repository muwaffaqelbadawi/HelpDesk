namespace HelpDesk.Features.Auth.Roles.GetAll;

public sealed record GetAllUserRolesResponse(
    IReadOnlyCollection<string> Roles);
