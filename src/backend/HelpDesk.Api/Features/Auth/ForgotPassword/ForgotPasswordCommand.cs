namespace HelpDesk.Features.Auth.ForgotPassword;

public sealed record ForgotPasswordCommand(
    Guid UserId,
    string Email);
