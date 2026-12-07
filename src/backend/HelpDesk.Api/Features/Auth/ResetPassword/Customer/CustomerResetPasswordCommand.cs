namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed record CustomerResetPasswordCommand(
    Guid UserId,
    string NewPassword);
