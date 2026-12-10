using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordHandler
    : ICommandHandler<ForgotPasswordCommand, ForgotPasswordResponse>
{
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IResetPasswordLinkService _resetPasswordLinkService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<ForgotPasswordHandler> _logger;

    public ForgotPasswordHandler(
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IResetPasswordLinkService resetPasswordLinkService,
        IDomainEventDispatcher dispatcher,
        ILogger<ForgotPasswordHandler> logger)
    {
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _resetPasswordLinkService = resetPasswordLinkService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<ForgotPasswordResponse> HandleAsync(
        ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        // user
        var user = await _userReader.GetUserByEmailAsync(command.Email);

        if (user is null)
        {
            // Prevent enumeration
            _logger.LogInformation(
                "Password reset requested for non-existent email");

            return new ForgotPasswordResponse(
                Message: "If the email is associated with an account, " +
                "a password reset email has been sent.");
        }

        // user ID
        var userId = user.Id;

        // username
        var username = user.UserName;

        // email
        var email = user.Email;

        if (string.IsNullOrWhiteSpace(username)
            || string.IsNullOrWhiteSpace(email))
        {
            _logger.LogWarning(
                "Password reset requested but user has missing username or email for user {UserId}",
                userId);

            return new ForgotPasswordResponse(
                Message: "If the email is associated with an account, " +
                "a password reset email has been sent.");
        }

        // Successful log
        _logger.LogInformation("Password for user {UserId} has been reset successfully",
            userId);

        // now
        var now = _dateTimeService.UtcNow;

        // reset link
        var resetLink = await _resetPasswordLinkService.BuildAsync(user);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new PasswordForgottenEvent(
                userId,
                username,
                email,
                resetLink,
                now),
            cancellationToken: cancellationToken);

        return new ForgotPasswordResponse(
            Message: "If the email is associated with an account, a password reset email has been sent.");
    }
}
