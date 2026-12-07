namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed record AdminChangePasswordBody(
    Guid SessionId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);
