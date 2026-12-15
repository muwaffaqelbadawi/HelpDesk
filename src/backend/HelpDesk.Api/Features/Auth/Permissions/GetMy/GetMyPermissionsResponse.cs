namespace HelpDesk.Features.Auth.Permissions.GetMy;

public sealed record GetMyPermissionsResponse(
    IReadOnlyCollection<string> Permissions);
