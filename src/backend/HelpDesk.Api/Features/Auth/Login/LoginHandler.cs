using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Login;

public sealed class LoginHandler
    : ICommandHandler<LoginCommand, TokenResult>
{
    private readonly IIdentityResolver _identityResolver;
    private readonly IUserSessionService _userSessionService;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserContext _userContext;
    private readonly IChangePasswordLinkService _changePasswordLinkService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<LoginHandler> _logger;

    public LoginHandler(
        IIdentityResolver identityResolver,
        IUserSessionService userSessionService,
        ITokenIssuer tokenIssuer,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IUserContext userContext,
        IChangePasswordLinkService changePasswordLinkService,
        IDomainEventDispatcher dispatcher,
        ILogger<LoginHandler> logger)
    {
        _identityResolver = identityResolver;
        _userSessionService = userSessionService;
        _tokenIssuer = tokenIssuer;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _userContext = userContext;
        _changePasswordLinkService = changePasswordLinkService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<TokenResult> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        // Resolve user name
        var user = await _identityResolver.ResolveUserName(
            command,
            cancellationToken);

        // Resolve password
        await _identityResolver.ResolvePassword(
            user,
            command);

        // Generate userSessionId
        var userSessionId = Guid.NewGuid();

        // Set the time now
        var now = _dateTimeService.UtcNow;

        // user ID
        var userId = user.Id;

        // Create the UserSession object
        var userSession = _userSessionService.CreateUserSession(
            userId,
            userSessionId,
            command.StaySignedIn,
            now);

        // Create the token using the same session ID
        var token = _tokenIssuer.IssueTokenObject(
            user,
            userSessionId,
            userSession.ExpiresAt
                ?? throw new InvalidOperationException(
                    "A user session must have an expiration."));

        // Persist the refresh token returned to the client
        var refreshToken = _tokenIssuer.CreateRefreshTokenObject(
            user,
            userSessionId,
            token);

        await _userRepository.CompleteLoginAsync(
            userId,
            userSession,
            refreshToken,
            now,
            cancellationToken);

        // username
        var username = user.UserName;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidUserName"] = ["The entered username is invalid."]
                });
        }

        // email
        var email = user.Email;

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidEmail"] = ["The entered email is invalid."]
                });
        }

        // IP Address
        var ipAddress = _userContext.IpAddress;

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidIpAddress"] = ["IP address is invalid."]
                });
        }

        // browser
        var browser = _userContext.Browser;

        if (string.IsNullOrWhiteSpace(browser))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["InvalidBrowser"] = ["browser is invalid."]
                });
        }

        // change password link
        var changePasswordLink = await _changePasswordLinkService.BuildAsync(user);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new LoginEvent(
                UserId: userId,
                UserName: username,
                Email: email,
                IpAddress: ipAddress,
                Browser: browser,
                ChangePasswordLink: changePasswordLink,
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation(
            "User {userId} logged in successfully",
            userId);

        return token;
    }
}
