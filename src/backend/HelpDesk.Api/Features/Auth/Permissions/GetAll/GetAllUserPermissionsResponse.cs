namespace HelpDesk.Features.Auth.Permissions.GetAll;

public sealed record GetAllUserPermissionsResponse(
    IReadOnlyCollection<string> Permissions);
