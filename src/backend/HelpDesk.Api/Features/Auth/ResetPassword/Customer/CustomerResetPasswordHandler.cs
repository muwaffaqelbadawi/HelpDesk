using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed class CustomerResetPasswordHandler : ICommandHandler<CustomerResetPasswordCommand>
{
    private readonly IUserContext _userContext;
    private readonly IResetPasswordService _resetPasswordService;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<CustomerResetPasswordHandler> _logger;

    public CustomerResetPasswordHandler(
        IUserContext userContext,
        IResetPasswordService resetPasswordService,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IUserSessionRepository userSessionRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IDomainEventDispatcher dispatcher,
        ILogger<CustomerResetPasswordHandler> logger)
    {
        _userContext = userContext;
        _resetPasswordService = resetPasswordService;
        _userRepository = userRepository;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _userSessionRepository = userSessionRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task HandleAsync(
        CustomerResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = command.UserId;

        // user
        var user = await _userReader.GetUserAsync(userId.ToString())
            ?? throw new UserNotFoundException();

        // reset token
        var resetToken = await _resetPasswordService.GeneratePasswordAsync(user);

        var result = await _resetPasswordService.ResetPasswordAsync(
            user,
            resetToken,
            command.NewPassword);

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "Failed to reset password for user: {ser}." +
                "Errors: {Errors}.",
                userId,
                string.Join(", ", result.Errors.First().Description));

            if (result.Errors.Any(e => e.Code == "InvalidToken"))
            {
                throw new AuthenticationFailedException("Reset token is invalid or expired.");
            }

            throw new PasswordResetFailedException(
                errors: new()
                {
                    ["password"] =
                    [
                        result.Errors.First().Description
                    ],
                });
        }

        // now
        var now = _dateTimeService.UtcNow;

        // update password
        var rows = await _userRepository.UpdatePasswordRelatedPropertiesAsync(
            userId,
            now,
            cancellationToken);

        if (rows == 0)
        {
            throw new ConcurrencyException(
                $"Password for user {userId} was reset by another user.");
        }

        // User repo
        await _userRepository.UpdateAsync(
            user,
            cancellationToken);

        // session ID
        var sessionId = _userContext.SessionId;

        // revoke all sessions across all devices
        var revokedSessions = await _userSessionRepository.RevokeAllAsync(
            userId,
            now,
            cancellationToken);

        if (revokedSessions == 0)
        {
            _logger.LogWarning(
                "User {UserId} attempted to log out, " +
                "but no active session was found for session ID {SessionId}",
                userId,
                sessionId);

            throw new ConcurrencyException($"Session {sessionId} was already revoked.");
        }

        // revoke all refresh tokens across all devices
        var revokedRefreshTokens = await _refreshTokenRepository.RevokeAllAsync(
            userId,
            now,
            cancellationToken);

        // Success log
        _logger.LogInformation(
            "User {UserId} logged out from all devices. " +
            "All user sessions terminated" +
            "Terminated {RevokedSessions} active sessions. " +
            "Revoked {RevokedRefreshTokens} active refresh tokens",
            userId,
            revokedSessions,
            revokedRefreshTokens);

        // Successful log
        _logger.LogInformation(
            "User: {user} password was reset successfully.",
            userId);

        var username = user.UserName;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidUserName"] = ["The entered username is invalid."]
                });
        }

        var email = user.Email;

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidEmail"] = ["The entered email is invalid."]
                });
        }

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new CustomerPasswordResetEvent(
                UserId: userId,
                UserName: username,
                Email: email,
                OccurredAt: now),
            cancellationToken: cancellationToken);
    }
}
