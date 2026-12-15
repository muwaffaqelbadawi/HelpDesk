namespace HelpDesk.Features.Auth.Modules.GetMy;

public sealed record GetMyModulesResponse(
    IReadOnlyCollection<string> Modules);
