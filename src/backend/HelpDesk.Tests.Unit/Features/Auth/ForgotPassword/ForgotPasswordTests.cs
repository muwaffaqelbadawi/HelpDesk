using HelpDesk.Features.Auth.ForgotPassword;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordTests
{
    [Fact]
    public async Task Should_forgot_password_successfully()
    {
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var resetPasswordLinkService = new Mock<IResetPasswordLinkService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<ForgotPasswordHandler>>();

        // SUT (System Under Test)
        var handler = new ForgotPasswordHandler(
            userReader.Object,
            dateTimeService.Object,
            resetPasswordLinkService.Object,
            dispatcher.Object,
            logger.Object);

        // now
        var now = DateTimeOffset.UtcNow;

        dateTimeService
            .Setup(x => x.UtcNow)
            .Returns(now);

        resetPasswordLinkService
            .Setup(x => x.BuildAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync("https://example.com/reset-password?token=abc123");

        var userId = Guid.NewGuid();

        var command = new ForgotPasswordCommand(
            userId,
            "test@example.com");

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "testuser",
            Email = "test@example.com"
        };

        userReader
            .Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync(user);

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal(
            "If the email is associated with an account, a password reset email has been sent.",
            result.Message);

        dispatcher.Verify(
           x => x.DispatchAsync(
               It.IsAny<IDomainEvent>(),
               It.IsAny<CancellationToken>()),
           Times.Once);
    }

    [Fact]
    public async Task Should_return_generic_message_when_user_username_or_email_is_missing()
    {
        // Arrange
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var resetPasswordLinkService = new Mock<IResetPasswordLinkService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<ForgotPasswordHandler>>();

        var handler = new ForgotPasswordHandler(
            userReader.Object,
            dateTimeService.Object,
            resetPasswordLinkService.Object,
            dispatcher.Object,
            logger.Object);

        var userId = Guid.NewGuid();
        var email = "user@example.com";

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = null,
            Email = email
        };

        userReader
            .Setup(x => x.GetUserAsync(userId.ToString()))
            .ReturnsAsync(user);

        var command = new ForgotPasswordCommand(
            userId,
            email);

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal(
            "If the email is associated with an account, a password reset email has been sent.",
            result.Message);

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.IsAny<IDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
