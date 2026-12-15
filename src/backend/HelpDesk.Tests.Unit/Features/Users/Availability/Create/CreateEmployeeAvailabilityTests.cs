using HelpDesk.Features.Users.Availability.Create;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Unit.TestData;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.Availability.Create;

public sealed class CreateEmployeeAvailabilityTests
{
    [Fact]
    public async Task Should_Create_Employee_Availability()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var userRepository = new Mock<IUserRepository>();
        var userReader = new Mock<IUserReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CreateEmployeeAvailabilityHandler>>();

        var handler = new CreateEmployeeAvailabilityHandler(
            userContext.Object,
            userRepository.Object,
            userReader.Object,
            dateTimeService.Object,
            dispatcher.Object,
            logger.Object);

        var userId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(userId);

        var employee = TestUser.CreateEmployee(userId);

        userReader
            .Setup(x => x.GetEmployeeByUserIdAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var now = new DateTimeOffset(
            2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        var command = new CreateEmployeeAvailabilityCommand(
            Status: AvailabilityStatus.Available,
            Reason: AvailabilityReason.Vacation,
            StartsAt: now,
            EndsAt: now.AddDays(1),
            Message: "Testing availability");

        IReadOnlyCollection<EmployeeAvailabilityData> previousAvailabilities = [];

        IReadOnlyCollection<EmployeeAvailabilityData> newAvailabilities =
        [
            new()
            {
                Status = command.Status,
                Reason = command.Reason,
                StartsAt = command.StartsAt,
                EndsAt = command.EndsAt,
                Message = command.Message
            }
        ];

        userReader
            .SetupSequence(x => x.GetEmployeeAvailabilitiesAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(previousAvailabilities)
            .ReturnsAsync(newAvailabilities);

        var availability = new EmployeeAvailability
        {
            EmployeeId = employee.Id,
            Status = command.Status,
            Reason = command.Reason,
            StartsAt = command.StartsAt,
            EndsAt = command.EndsAt,
            Message = command.Message
        };

        userRepository
            .Setup(x => x.AddEmployeeAvailabilityAsync(
                It.Is<EmployeeAvailability>(a =>
                    a.EmployeeId == availability.EmployeeId &&
                    a.Status == availability.Status &&
                    a.Reason == availability.Reason &&
                    a.StartsAt == availability.StartsAt &&
                    a.EndsAt == availability.EndsAt &&
                    a.Message == availability.Message),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        userRepository.Verify(
            x => x.AddEmployeeAvailabilityAsync(
                It.Is<EmployeeAvailability>(a =>
                    a.EmployeeId == availability.EmployeeId &&
                    a.Status == availability.Status &&
                    a.Reason == availability.Reason &&
                    a.StartsAt == availability.StartsAt &&
                    a.EndsAt == availability.EndsAt &&
                    a.Message == availability.Message),
                It.IsAny<CancellationToken>()),
            Times.Once());

        userReader.Verify(
            x => x.GetEmployeeAvailabilitiesAsync(
                userId,
                It.IsAny<CancellationToken>()),
            Times.Exactly(2));

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.Is<EmployeeAvailabilityCreatedEvent>(
                    @event =>
                        @event.PreviousAvailabilities != null &&
                        @event.NewAvailabilities != null &&
                        @event.PreviousAvailabilities.SequenceEqual(
                            previousAvailabilities) &&
                        @event.NewAvailabilities.SequenceEqual(
                            newAvailabilities) &&
                        @event.OccurredAt == now),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }
}
