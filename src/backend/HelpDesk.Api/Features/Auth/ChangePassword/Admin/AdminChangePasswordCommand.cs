using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed record AdminChangePasswordCommand(
    Guid UserId,
    Guid SessionId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword) : ISystemCommand;
