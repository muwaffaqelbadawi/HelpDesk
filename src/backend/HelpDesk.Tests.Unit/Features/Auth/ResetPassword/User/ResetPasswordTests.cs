using HelpDesk.Features.Auth.ResetPassword.Customer;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Auth.ResetPassword.User;

public sealed class ResetPasswordTests
{
    [Fact]
    public async Task Should_reset_password_successfully()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var resetPasswordService = new Mock<IResetPasswordService>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userSessionRepository = new Mock<IUserSessionRepository>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CustomerResetPasswordHandler>>();

        // SUT (System Under Test)
        var handler = new CustomerResetPasswordHandler(
            userContext.Object,
            resetPasswordService.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            userSessionRepository.Object,
            refreshTokenRepository.Object,
            dispatcher.Object,
            logger.Object);

        // session ID
        var sessionId = Guid.NewGuid();

        userContext
            .Setup(x => x.SessionId)
            .Returns(sessionId);

        // user
        var user = new ApplicationUser();

        // user account data
        var userAccountData = new UserAccountData();

        // command
        var command = new CustomerResetPasswordCommand(
            UserId: Guid.NewGuid(),
            NewPassword: "new_password");

        // user ID
        var userId = command.UserId;

        // now
        var now = DateTimeOffset.UtcNow;

        dateTimeService
            .Setup(x => x.UtcNow)
            .Returns(now);

        userSessionRepository
            .Setup(x => x.RevokeAllAsync(
                userId,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        refreshTokenRepository
            .Setup(x => x.RevokeAllAsync(
                userId,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // access token
        var accessToken = "access_token";

        // refresh token
        var refreshToken = "refresh_token";

        var accessTokenExpiresAt = now.AddHours(1);
        var refreshTokenExpiresAt = now.AddDays(7);
        DateTimeOffset? userSessionExpiresAt = now.AddHours(1);

        // expected token result
        var tokenResult = new TokenResult(
            accessToken,
            refreshToken,
            accessTokenExpiresAt,
            refreshTokenExpiresAt);

        // user reader
        userReader
            .Setup(x => x.GetUserAsync(userId.ToString()))
            .ReturnsAsync(user);

        var resetToken = "reset_token";

        // reset password service
        resetPasswordService
            .Setup(x => x.GeneratePasswordAsync(user))
            .ReturnsAsync(resetToken);

        resetPasswordService
            .Setup(x => x.ResetPasswordAsync(
                user,
                resetToken,
                command.NewPassword))
            .ReturnsAsync(IdentityResult.Success);

        // user repository
        userRepository
            .Setup(x => x.UpdatePasswordRelatedPropertiesAsync(
                userId,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // userRepository
        userRepository
            .Setup(x => x.UpdateAsync(
                user,
                It.IsAny<CancellationToken>()));

        // user reader
        userReader
            .Setup(x => x.GetByIdAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(userAccountData);

        // Act
        await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        dispatcher.Verify(
            x => x.DispatchAsync(
                It.IsAny<IDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
