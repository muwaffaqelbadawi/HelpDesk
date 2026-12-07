using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Customer;

public sealed record CustomerChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword) : ISystemCommand;
