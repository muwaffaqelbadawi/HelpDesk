namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class AuthUserData
{
    public bool MustResetPassword { get; init; }
    public IReadOnlyCollection<string> Roles { get; init; } = [];
}
