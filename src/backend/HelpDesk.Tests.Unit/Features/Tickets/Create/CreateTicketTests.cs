using System.Text;
using HelpDesk.Features.Tickets.Create;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Tickets.Create;

public sealed class CreateTicketTests
{
    [Fact]
    public async Task Should_create_ticket()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var ticketRepository = new Mock<ITicketRepository>();
        var numberingService = new Mock<INumberingService>();
        var dateTimeService = new Mock<IDateTimeService>();
        var attachmentStorage = new Mock<IAttachmentStorage>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<CreateTicketHandler>>();

        // SUT (System Under Test)
        var handler = new CreateTicketHandler(
            userContext.Object,
            ticketRepository.Object,
            numberingService.Object,
            dateTimeService.Object,
            attachmentStorage.Object,
            dispatcher.Object,
            logger.Object);

        // Mock user context to return a specific user ID
        var userId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(userId);

        // Mock numbering service to return a specific ticket number
        var ticketNumber = string.Empty;

        numberingService
            .Setup(x => x.GetNextTicketNumberAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticketNumber);

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        attachmentStorage
            .Setup(x => x.UploadAsync(
                It.IsAny<Guid>(),
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid attachmentId, Stream file, CancellationToken cancellationToken) =>
            {
                // Simulate the upload and return the storage key
                return attachmentId.ToString();
            });

        var fileContent = Encoding.UTF8.GetBytes("Test attachment content");

        var stream = new MemoryStream(fileContent);

        var attachment = new FormFile(
            stream,
            0,
            fileContent.Length,
            "Attachments",
            "test.txt")
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/plain"
        };

        // Create a command with ticket details
        var command = new CreateTicketCommand(
            TicketTitle: "Ticket title",
            TicketSubject: "Ticket subject",
            CommentContent: "Comment content",
            Attachments: new List<IFormFile> { attachment });

        // Variable to capture the created ticket
        Ticket? ticket = null;
        TicketComment? comment = null;
        List<TicketAttachment>? capturedAttachments = null;

        // Capture the created ticket for assertions
        ticketRepository
            .Setup(x => x.AddAsync(
                It.IsAny<Ticket>(),
                It.IsAny<TicketComment>(),
                It.IsAny<List<TicketAttachment>>(),
                It.IsAny<CancellationToken>()))
            .Callback<Ticket, TicketComment, List<TicketAttachment>, CancellationToken>(
            (t, c, attachments, ct) =>
            {
                ticket = t;
                comment = c;
                capturedAttachments = attachments;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, ticket!.Id);
        Assert.Equal(ticketNumber, ticket.Number);
        Assert.Equal(command.TicketTitle, ticket.Title);
        Assert.Equal(command.TicketSubject, ticket.Subject);
        Assert.Equal(userId, ticket.CreatedById);
        Assert.Equal(now, ticket.CreatedAt);

        // Verify
        ticketRepository.Verify(
            x => x.AddAsync(
                It.IsAny<Ticket>(),
                It.IsAny<TicketComment>(),
                It.IsAny<List<TicketAttachment>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.Is<TicketCreatedEvent>(
                    @event =>
                        @event.UserId == userId &&
                        @event.TicketId == ticket.Id &&
                        @event.OccurredAt == now),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }
}
