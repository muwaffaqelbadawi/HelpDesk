namespace HelpDesk.Features.Auth.ChangePassword.Customer;

public sealed record CustomerChangePasswordBody(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);
