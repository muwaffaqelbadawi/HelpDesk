using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ResetPassword.Admin;

public sealed class AdminResetPasswordHandler : ICommandHandler<AdminResetPasswordCommand>
{
    private readonly IUserContext _userContext;
    private readonly IResetPasswordService _resetPasswordService;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<AdminResetPasswordHandler> _logger;

    public AdminResetPasswordHandler(
        IUserContext userContext,
        IResetPasswordService resetPasswordService,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IUserSessionRepository userSessionRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IDomainEventDispatcher dispatcher,
        ILogger<AdminResetPasswordHandler> logger)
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
        AdminResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        // admin ID
        var currentUserId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // user
        var user = await _userReader.GetUserAsync(userId.ToString())
            ?? throw new UserNotFoundException();

        // reset token
        var resetToken = await _resetPasswordService.GeneratePasswordAsync(user);

        // new password
        var newPassword = command.NewPassword;

        var result = await _resetPasswordService.ResetPasswordAsync(
            user,
            resetToken,
            newPassword);

        // Check if the password reset succeeded
        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "Failed to reset password for user {UserId} by admin {admin}. Errors: {Errors}",
                user.Id,
                currentUserId,
                string.Join(", ", result.Errors.First().Description));

            // Check for specific error types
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

        // rows
        var rows = await _userRepository.ResetPasswordAsync(
            userId,
            now,
            cancellationToken);

        if (rows == 0)
        {
            throw new ConcurrencyException(
                $"Password for user {userId} was reset by another user.");
        }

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
            "Current session revoked. " +
            "Terminated {RevokedSessions} active sessions. " +
            "Revoked {RevokedRefreshTokens} active refresh tokens",
            userId,
            revokedSessions,
            revokedRefreshTokens);

        // Successful log
        _logger.LogInformation(
            "User {UserId} password was reset successfully by admin: {admin}",
            userId,
            currentUserId);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new AdminPasswordResetEvent(
                User: user,
                OccurredAt: now),
            cancellationToken: cancellationToken);
    }
}
