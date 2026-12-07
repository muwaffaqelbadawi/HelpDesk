using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Logout.All;

public sealed class LogoutAllHandler
    : ICommandHandler<LogoutAllCommand>
{
    private readonly IUserContext _userContext;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<LogoutAllHandler> _logger;

    public LogoutAllHandler(
        IUserContext userContext,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IUserSessionRepository userSessionRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IDomainEventDispatcher dispatcher,
        ILogger<LogoutAllHandler> logger)
    {
        _userContext = userContext;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _userSessionRepository = userSessionRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task HandleAsync(
        LogoutAllCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // session ID
        var sessionId = _userContext.SessionId;

        // now
        var now = _dateTimeService.UtcNow;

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
            "All user active sessions terminated" +
            "Terminated {RevokedSessions} active sessions. " +
            "Revoked {RevokedRefreshTokens} active refresh tokens",
            userId,
            revokedSessions,
            revokedRefreshTokens);

        // Retrieve current user for domain event
        var user = await _userReader.GetUserAsync(userId.ToString())
            ?? throw new UserNotFoundException();

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new LogoutAllEvent(
                User: user,
                OccurredAt: now,
                SessionId: sessionId),
            cancellationToken: cancellationToken);
    }
}
