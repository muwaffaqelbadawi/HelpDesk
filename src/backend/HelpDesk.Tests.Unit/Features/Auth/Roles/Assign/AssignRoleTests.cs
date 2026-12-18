using HelpDesk.Features.Auth.Roles.Assign;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Auth.Roles.Assign;

public sealed class AssignRoleTests
{
    [Fact]
    public async Task Should_update_existing_user_role()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var rolesRepository = new Mock<IRolesRepository>();
        var dateTimeService = new Mock<IDateTimeService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<AssignRoleHandler>>();

        // SUT (System Under Test)
        var handler = new AssignRoleHandler(
            userContext.Object,
            rolesRepository.Object,
            dateTimeService.Object,
            dispatcher.Object,
            logger.Object);

        // provide a concrete current user id and configure the substitute
        var currentUserId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(currentUserId);

        // Create new role ID
        var roleId = Guid.NewGuid();

        // create new user ID
        var userId = Guid.NewGuid();

        // create new clock
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        // Assign a command with role details
        var command = new AssignRoleCommand(
            userId,
            roleId);

        rolesRepository
            .Setup(x => x.UpdateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Assign a command with role details
        rolesRepository
            .Setup(x => x.AddAsync(
                It.IsAny<ApplicationUserRole>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        rolesRepository.Verify(
            x => x.UpdateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_create_new_user_role_when_not_existing()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var rolesRepository = new Mock<IRolesRepository>();
        var dateTimeService = new Mock<IDateTimeService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<AssignRoleHandler>>();

        // SUT (System Under Test)
        var handler = new AssignRoleHandler(
            userContext.Object,
            rolesRepository.Object,
            dateTimeService.Object,
            dispatcher.Object,
            logger.Object);

        // provide a concrete current user id and configure the substitute
        var currentUserId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(currentUserId);

        // Create new role ID
        var roleId = Guid.NewGuid();

        // create new user ID
        var userId = Guid.NewGuid();

        // create new clock
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        // Assign a command with role details
        var command = new AssignRoleCommand(
            userId,
            roleId);

        rolesRepository
            .Setup(x => x.UpdateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var newRole = new ApplicationUserRole
        {
            UserId = userId,
            RoleId = roleId,
            AssignedAt = now,
            AssignedById = currentUserId
        };

        rolesRepository
            .Setup(x => x.AddAsync(
                newRole,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        rolesRepository.Verify(
            x => x.UpdateAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
