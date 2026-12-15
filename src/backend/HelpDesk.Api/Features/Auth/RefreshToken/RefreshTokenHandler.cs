using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Infrastructure.Services.UserSession;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Options;

namespace HelpDesk.Features.Auth.RefreshToken;

public sealed class RefreshTokenHandler
    : ICommandHandler<RefreshTokenCommand, TokenResult>
{
    private readonly IRefreshTokenReader _refreshTokenReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IUserReader _userReader;
    private readonly IUserSessionReader _userSessionReader;
    private readonly IOptions<UserSessionOptions> _userSessionOptions;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<RefreshTokenHandler> _logger;

    public RefreshTokenHandler(
        IRefreshTokenReader refreshTokenReader,
        IDateTimeService dateTimeService,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenIssuer tokenIssuer,
        IUserReader userReader,
        IUserSessionReader userSessionReader,
        IOptions<UserSessionOptions> userSessionOptions,
        IDomainEventDispatcher dispatcher,
        ILogger<RefreshTokenHandler> logger)
    {
        _refreshTokenReader = refreshTokenReader;
        _dateTimeService = dateTimeService;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenIssuer = tokenIssuer;
        _userReader = userReader;
        _userSessionReader = userSessionReader;
        _userSessionOptions = userSessionOptions;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<TokenResult> HandleAsync(
        RefreshTokenCommand command,
        CancellationToken cancellationToken)
    {
        var existingRefreshToken = await _refreshTokenReader.GetRefreshTokenAsync(
            command.RefreshToken,
            cancellationToken);

        if (existingRefreshToken is null)
        {
            _logger.LogWarning("Invalid refresh token.");

            throw new AuthenticationFailedException("Invalid refresh token.");
        }

        var userId = existingRefreshToken.UserId;

        var revokedAt = existingRefreshToken.RevokedAt;

        // now
        var now = _dateTimeService.UtcNow;

        // Check if already revoked
        if (revokedAt is not null)
        {
            _logger.LogWarning(
               "Refresh token reused or revoked for user {UserId}. Revoked at: {RevokedAt}",
               userId,
               revokedAt);

            await _refreshTokenRepository.RevokeAllAsync(
                userId,
                now,
                cancellationToken);

            throw new AuthenticationFailedException("Invalid refresh token.");
        }

        var userSession = await _userSessionReader.GetCurrentAsync(
            existingRefreshToken.UserSessionId,
            cancellationToken);

        if (userSession is null
            || userSession.UserId != userId
            || userSession.ExpiresAt is null
            || userSession.ExpiresAt <= now
            || userSession.RevokedAt is not null)
        {
            _logger.LogWarning("User session expired for user {userId}.", userId);

            throw new AuthenticationFailedException("User session has expired.");
        }

        var expiresAt = existingRefreshToken.ExpiresAt;

        var isExpired = expiresAt <= now;

        if (isExpired)
        {
            _logger.LogWarning("Expired refresh token used for user {userId}.", userId);

            throw new AuthenticationFailedException("Refresh token has expired.");
        }

        var user = await _userReader.GetUserAsync(userId.ToString())
            ?? throw new UserNotFoundException();

        var userSessionId = existingRefreshToken.UserSessionId;

        var sessionLifetime = userSession.IsPersistent
            ? _userSessionOptions.Value.PersistentSessionLifetime
            : _userSessionOptions.Value.DefaultSessionLifetime;

        var candidateSessionExpiresAt = now.Add(sessionLifetime);

        var refreshTokenExpiresAt = userSession.ExpiresAt.Value > candidateSessionExpiresAt
            ? userSession.ExpiresAt.Value
            : candidateSessionExpiresAt;

        var token = _tokenIssuer.IssueTokenObject(
            user,
            userSessionId,
            refreshTokenExpiresAt);

        var replacementRefreshToken = _tokenIssuer.CreateRefreshTokenObject(
            user,
            userSessionId,
            token);

        var persistedSessionExpiresAt = await _refreshTokenRepository.RotateAsync(
            existingRefreshToken.Id,
            replacementRefreshToken,
            now,
            sessionLifetime,
            cancellationToken)
                ?? throw new AuthenticationFailedException("Invalid refresh token.");

        token = token with
        {
            RefreshTokenExpiresAt = persistedSessionExpiresAt
        };

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new TokenRefreshedEvent(
                OccurredAt: now),
            cancellationToken);

        return token;
    }
}
