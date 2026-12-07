namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed record CustomerResetPasswordBody(
    Guid UserId,
    string ResetToken,
    string NewPassword,
    string ConfirmPassword);
