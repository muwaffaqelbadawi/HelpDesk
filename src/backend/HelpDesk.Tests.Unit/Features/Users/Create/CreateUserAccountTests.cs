using HelpDesk.Features.Users.Create;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.UserStatuses;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Unit.TestData;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.Create;

public sealed class CreateUserAccountTests
{
    [Fact]
    public async Task Should_create_user_account()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var userRepository = new Mock<IUserRepository>();
        var passwordGenerator = new Mock<ITemporaryPasswordGenerator>();
        var numberingService = new Mock<INumberingService>();
        var dateTimeService = new Mock<IDateTimeService>();
        var changePasswordLinkService = new Mock<IChangePasswordLinkService>();
        var changePasswordLinkExpirationService = new Mock<IChangePasswordLinkExpirationService>();
        var queueEmailService = new Mock<IQueueEmailService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CreateUserAccountHandler>>();

        var handler = new CreateUserAccountHandler(
            userContext.Object,
            userRepository.Object,
            passwordGenerator.Object,
            numberingService.Object,
            dateTimeService.Object,
            changePasswordLinkService.Object,
            changePasswordLinkExpirationService.Object,
            dispatcher.Object,
            logger.Object);

        // Mock user context to return a specific user admin ID
        var currentUserId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(currentUserId);

        // Mock numbering service to return a specific employee number
        var employeeNumber = string.Empty;

        numberingService
            .Setup(x => x.GetNextEmployeeNumberAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(employeeNumber);

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        var userId = Guid.NewGuid();

        var user = TestUser.CreateUser(userId);

        changePasswordLinkService
            .Setup(x => x.BuildAsync(
                It.IsAny<ApplicationUser>()))
            .ReturnsAsync(It.IsAny<string>);

        changePasswordLinkExpirationService
            .Setup(x => x.ExpiresAt())
            .Returns(It.IsAny<string>);

        var uniqueId = Guid.NewGuid().ToString("N")[..10];

        var command = new CreateUserAccountCommand(
            UserName: $"testuser-{uniqueId}",
            Email: $"testuser-{uniqueId}@example.com",
            FullEnName: "John Doe",
            FullArName: "جون دو");

        // Variable to capture the created employee and user
        Employee createdEmployee = null!;

        ApplicationUser createdUser = null!;

        // Mock user repository to capture the user being added
        userRepository
            .Setup(x => x.AddAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<Employee>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Callback<ApplicationUser, Employee, string, CancellationToken>(
                (user, employee, password, cancellationToken) =>
                {
                    user.Id = userId;
                    employee.UserId = userId;
                    createdEmployee = employee;
                    createdUser = user;
                });

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        // Verify that the result is not null
        Assert.NotNull(result);

        // Verify that the created employee
        Assert.Equal(employeeNumber, createdEmployee.Number);
        Assert.Equal(userId, createdEmployee.UserId);
        Assert.Equal(command.FullEnName, createdEmployee.FullEnName);
        Assert.Equal(command.FullArName, createdEmployee.FullArName);
        Assert.Equal(currentUserId, createdEmployee.CreatedById);
        Assert.Equal(now, createdEmployee.CreatedAt);

        // Verify that the created user
        Assert.Equal(command.UserName, createdUser.UserName);
        Assert.Equal(command.Email, createdUser.Email);
        Assert.Equal(UserStatusIds.Active, createdUser.StatusId);
        Assert.Null(createdUser.LastPasswordChangedAt);
        Assert.True(createdUser.MustResetPassword);
        Assert.Equal(currentUserId, createdUser.CreatedById);
        Assert.Equal(now, createdUser.CreatedAt);

        // Test the dependencies were called as expected
        userRepository.Verify(
            x => x.AddAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<Employee>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                Times.Once());

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.Is<UserAccountCreatedEvent>(
                    @event =>
                        @event.UserId == createdUser.Id &&
                        @event.UserName == command.UserName &&
                        @event.Email == command.Email &&
                        @event.TempPassword == It.IsAny<string>() &&
                        @event.ChangePasswordLink == It.IsAny<string>() &&
                        @event.ChangePasswordLinkExpiresAt == It.IsAny<string>() &&
                        @event.OccurredAt == now),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }
}
