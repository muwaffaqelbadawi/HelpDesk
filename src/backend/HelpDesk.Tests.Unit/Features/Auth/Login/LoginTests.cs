using HelpDesk.Features.Auth.Login;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Auth.Login;

public sealed class LoginTests
{
    [Theory]
    [InlineData(false, 30)]
    [InlineData(true, 7 * 24 * 60)]
    public async Task Should_login_successfully(
        bool staySignedIn,
        int sessionLifetimeMinutes)
    {
        // Arrange
        var identityResolver = new Mock<IIdentityResolver>();
        var userSessionService = new Mock<IUserSessionService>();
        var tokenIssuer = new Mock<ITokenIssuer>();
        var userRepository = new Mock<IUserRepository>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userContext = new Mock<IUserContext>();
        var changePasswordLinkService = new Mock<IChangePasswordLinkService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<LoginHandler>>();

        // SUT (System Under Test)
        var handler = new LoginHandler(
            identityResolver.Object,
            userSessionService.Object,
            tokenIssuer.Object,
            userRepository.Object,
            dateTimeService.Object,
            userContext.Object,
            changePasswordLinkService.Object,
            dispatcher.Object,
            logger.Object);

        // create new user
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "testuser",
            Email = "testuser@example.com"
        };

        // resolve identity
        identityResolver
            .Setup(x => x.ResolveUserName(
                It.IsAny<LoginCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // resolve password
        identityResolver
            .Setup(x => x.ResolvePassword(
                It.IsAny<ApplicationUser>(),
                It.IsAny<LoginCommand>()));

        var now = DateTimeOffset.UtcNow;

        dateTimeService
            .Setup(x => x.UtcNow)
            .Returns(now);

        userContext
            .Setup(x => x.IpAddress)
            .Returns("Ip address");

        userContext
            .Setup(x => x.Browser)
            .Returns("Browser");

        changePasswordLinkService
            .Setup(x => x.BuildAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync("Change password link");

        var accessTokenExpiresAt = now.AddHours(1);
        var refreshTokenExpiresAt = now.AddMinutes(sessionLifetimeMinutes);

        // expected token result
        var tokenResult = new TokenResult(
            AccessToken: "access_token",
            RefreshToken: "refresh_token",
            AccessTokenExpiresAt: accessTokenExpiresAt,
            RefreshTokenExpiresAt: refreshTokenExpiresAt);

        // user session
        userSessionService
            .Setup(x => x.CreateUserSession(
                user.Id,
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                now))
            .Returns((Guid userId, Guid sessionId, bool _, DateTimeOffset _) =>
                new ApplicationUserSession
                {
                    Id = sessionId,
                    UserId = userId,
                    ExpiresAt = refreshTokenExpiresAt
                });

        tokenIssuer
            .Setup(x => x.IssueTokenObject(
                It.IsAny<ApplicationUser>(),
                It.IsAny<Guid>(),
                refreshTokenExpiresAt))
            .Returns(tokenResult);

        tokenIssuer
            .Setup(x => x.CreateRefreshTokenObject(
                user,
                It.IsAny<Guid>(),
                tokenResult))
            .Returns((ApplicationUser issuedUser, Guid sessionId, TokenResult issuedToken) =>
            new ApplicationRefreshToken
            {
                Token = issuedToken.RefreshToken,
                UserId = issuedUser.Id,
                UserSessionId = sessionId,
                ExpiresAt = issuedToken.RefreshTokenExpiresAt
            });

        userRepository
            .Setup(x => x.CompleteLoginAsync(
                user.Id,
                It.IsAny<ApplicationUserSession>(),
                It.IsAny<ApplicationRefreshToken>(),
                now,
                It.IsAny<CancellationToken>()));

        // create new user account data
        var userAccountData = new UserAccountData();

        var command = new LoginCommand(
            Username: string.Empty,
            Password: string.Empty,
            StaySignedIn: staySignedIn);

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal(tokenResult, result.Token);

        userSessionService.Verify(x => x.CreateUserSession(
            user.Id,
            It.IsAny<Guid>(),
            staySignedIn,
            now), Times.Once);

        tokenIssuer.Verify(x => x.IssueTokenObject(
            user,
            It.IsAny<Guid>(),
            refreshTokenExpiresAt), Times.Once);

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.IsAny<IDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
