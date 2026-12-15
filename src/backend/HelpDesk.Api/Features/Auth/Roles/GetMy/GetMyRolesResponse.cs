namespace HelpDesk.Features.Auth.Roles.GetMy;

public sealed record GetMyRolesResponse(
    IReadOnlyCollection<string> Roles);
