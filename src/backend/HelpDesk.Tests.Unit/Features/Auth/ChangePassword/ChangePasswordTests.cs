using HelpDesk.Features.Auth.ChangePassword.Customer;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Auth.ChangePassword;

public sealed class ChangePasswordTests
{
    [Fact]
    public async Task Should_change_password_successfully()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var changePasswordService = new Mock<IChangePasswordService>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userSessionRepository = new Mock<IUserSessionRepository>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CustomerChangePasswordHandler>>();

        // SUT (System Under Test)
        var handler = new CustomerChangePasswordHandler(
            userContext.Object,
            changePasswordService.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            userSessionRepository.Object,
            refreshTokenRepository.Object,
            dispatcher.Object,
            logger.Object);

        // user ID
        var userId = Guid.NewGuid();

        // create new user account data
        var userAccountData = new UserAccountData
        {
            UserId = userId
        };

        // session ID
        var sessionId = Guid.NewGuid();

        // create new user account data
        var user = new ApplicationUser();

        // now
        var now = DateTimeOffset.UtcNow;

        var tokenResult = new TokenResult(
            AccessToken: "access_token",
            RefreshToken: "refresh_token",
            AccessTokenExpiresAt: now.AddHours(1),
            RefreshTokenExpiresAt: now.AddHours(2));

        var command = new CustomerChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmPassword: "NewPassword123!");

        userContext
            .Setup(x => x.GuidUserId)
            .Returns(userId);

        userContext
            .Setup(x => x.SessionId)
            .Returns(sessionId);

        userReader
            .Setup(x => x.GetUserWithTimeZoneAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        changePasswordService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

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

        userRepository
            .Setup(x => x.UpdatePasswordRelatedPropertiesAsync(
                userId,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        userReader
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(userAccountData);

        // Act + Assert: expect the handler to throw a ConcurrencyException
        await handler.HandleAsync(
            command,
            CancellationToken.None);

        userRepository.Verify(
            x => x.UpdatePasswordRelatedPropertiesAsync(
                 userId,
                now,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_throw_ConcurrencyException_when_password_modified()
    {
        var userContext = new Mock<IUserContext>();
        var changePasswordService = new Mock<IChangePasswordService>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userSessionRepository = new Mock<IUserSessionRepository>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CustomerChangePasswordHandler>>();

        // SUT (System Under Test)
        var handler = new CustomerChangePasswordHandler(
            userContext.Object,
            changePasswordService.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            userSessionRepository.Object,
            refreshTokenRepository.Object,
            dispatcher.Object,
            logger.Object);

        // user ID
        var userId = Guid.NewGuid();

        // create new user account data
        var userAccountData = new UserAccountData();

        // session ID
        var sessionId = Guid.NewGuid();

        // create new user account data
        var user = new ApplicationUser();

        // now
        var now = DateTimeOffset.UtcNow;

        var tokenResult = new TokenResult(
            AccessToken: "access_token",
            RefreshToken: "refresh_token",
            AccessTokenExpiresAt: now.AddHours(1),
            RefreshTokenExpiresAt: now.AddHours(2));

        var command = new CustomerChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmPassword: "NewPassword123!");

        userContext
            .Setup(x => x.GuidUserId)
            .Returns(userId);

        userContext
            .Setup(x => x.SessionId)
            .Returns(sessionId);

        userReader
            .Setup(x => x.GetUserWithTimeZoneAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        changePasswordService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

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

        userRepository
            .Setup(x => x.UpdatePasswordRelatedPropertiesAsync(
                userId,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        userReader
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(userAccountData);

        var exception = await Assert.ThrowsAsync<ConcurrencyException>(
            () => handler.HandleAsync(
                    command,
                    CancellationToken.None));
    }

    [Fact]
    public async Task Should_throw_UserNotFoundException_when_user_not_found()
    {
        var userContext = new Mock<IUserContext>();
        var changePasswordService = new Mock<IChangePasswordService>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userSessionRepository = new Mock<IUserSessionRepository>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CustomerChangePasswordHandler>>();

        var handler = new CustomerChangePasswordHandler(
            userContext.Object,
            changePasswordService.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            userSessionRepository.Object,
            refreshTokenRepository.Object,
            dispatcher.Object,
            logger.Object);

        var userId = Guid.NewGuid();

        var command = new CustomerChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmPassword: "NewPassword123!");

        userContext
            .Setup(x => x.GuidUserId)
            .Returns(userId);

        userReader
            .Setup(x => x.GetUserWithTimeZoneAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApplicationUser?)null);

        var ex = await Assert.ThrowsAsync<UserNotFoundException>(
            () => handler.HandleAsync(command, CancellationToken.None));

        changePasswordService.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Should_throw_PasswordChangeFailedException_when_change_fails()
    {
        var userContext = new Mock<IUserContext>();
        var changePasswordService = new Mock<IChangePasswordService>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var userSessionRepository = new Mock<IUserSessionRepository>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CustomerChangePasswordHandler>>();

        var handler = new CustomerChangePasswordHandler(
            userContext.Object,
            changePasswordService.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            userSessionRepository.Object,
            refreshTokenRepository.Object,
            dispatcher.Object,
            logger.Object);

        var userId = Guid.NewGuid();
        var user = new ApplicationUser();

        var command = new CustomerChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmPassword: "NewPassword123!");

        userContext
            .Setup(x => x.GuidUserId)
            .Returns(userId);

        userReader
            .Setup(x => x.GetUserWithTimeZoneAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        changePasswordService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(
                IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Incorrect current password"
                    }));

        var ex = await Assert.ThrowsAsync<PasswordChangeFailedException>(
            () => handler.HandleAsync(command, CancellationToken.None));
    }
}
