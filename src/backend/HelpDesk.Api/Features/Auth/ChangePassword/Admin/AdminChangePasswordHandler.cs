using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ChangePassword.Admin;

public sealed class AdminChangePasswordHandler : ICommandHandler<AdminChangePasswordCommand>
{
    private readonly IUserContext _userContext;
    private readonly IChangePasswordService _changePasswordService;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<AdminChangePasswordHandler> _logger;

    public AdminChangePasswordHandler(
        IUserContext userContext,
        IChangePasswordService changePasswordService,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IUserSessionRepository userSessionRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IDomainEventDispatcher dispatcher,
        ILogger<AdminChangePasswordHandler> logger)
    {
        _userContext = userContext;
        _changePasswordService = changePasswordService;
        _userRepository = userRepository;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _userSessionRepository = userSessionRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task HandleAsync(
        AdminChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        // admin ID
        var adminId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // user
        var user = await _userReader.GetUserAsync(userId.ToString())
            ?? throw new UserNotFoundException();

        // change password
        var changePasswordResult = await _changePasswordService.ChangePasswordAsync(
            user,
            command.CurrentPassword,
            command.NewPassword);

        // Check if the password change succeeded
        if (!changePasswordResult.Succeeded)
        {
            _logger.LogWarning(
                "Failed to change password for user: {UserId}. Errors: {Errors}",
                userId,
                string.Join(", ", changePasswordResult.Errors.First().Description));

            throw new PasswordChangeFailedException(
                errors: new()
                {
                    ["password"] =
                    [
                        changePasswordResult.Errors.First().Description
                    ],
                });
        }

        // now
        var now = _dateTimeService.UtcNow;

        // update password-related properties
        var rows = await _userRepository.UpdatePasswordRelatedPropertiesAsync(
            userId,
            now,
            cancellationToken);

        if (rows == 0)
        {
            throw new ConcurrencyException(
                $"Password for user {userId} was modified or deleted by another user.");
        }

        // session ID
        var sessionId = command.SessionId;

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

        _logger.LogInformation(
            "User {UserId} logged out from all devices. " +
            "All user sessions terminated by admin {AdminId}" +
            "Terminated {RevokedSessions} active sessions. " +
            "Revoked {RevokedRefreshTokens} active refresh tokens",
            userId,
            adminId,
            revokedSessions,
            revokedRefreshTokens);

        // username
        var username = user.UserName;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["username"] = ["The entered username is invalid."]
                });
        }

        // email
        var email = user.Email;

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["email"] = ["The entered email is invalid."]
                });
        }

        // Success log
        _logger.LogInformation("User {UserId} changed password successfully",
           userId);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new AdminPasswordChangedEvent(
                userId,
                username,
                email,
                now),
            cancellationToken);
    }
}
