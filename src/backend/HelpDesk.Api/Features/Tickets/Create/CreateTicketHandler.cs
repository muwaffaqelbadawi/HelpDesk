using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.Create;

public sealed class CreateTicketHandler
    : ICommandHandler<CreateTicketCommand, CreateTicketResponse>
{
    private readonly IUserContext _userContext;
    private readonly ITicketRepository _ticketRepository;
    private readonly INumberingService _numberingService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IAttachmentStorage _attachmentStorage;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<CreateTicketHandler> _logger;

    public CreateTicketHandler(
        IUserContext userContext,
        ITicketRepository ticketRepository,
        INumberingService numberingService,
        IDateTimeService dateTimeService,
        IAttachmentStorage attachmentStorage,
        IDomainEventDispatcher dispatcher,
        ILogger<CreateTicketHandler> logger)
    {
        _userContext = userContext;
        _ticketRepository = ticketRepository;
        _numberingService = numberingService;
        _dateTimeService = dateTimeService;
        _attachmentStorage = attachmentStorage;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<CreateTicketResponse> HandleAsync(
        CreateTicketCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // now
        var now = _dateTimeService.UtcNow;

        // Numbering service
        var ticketNumber = await _numberingService.GetNextTicketNumberAsync(
            cancellationToken);

        // Ticket
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Number = ticketNumber,
            Title = command.TicketTitle,
            Subject = command.TicketSubject,
            CreatedById = userId,
            CreatedAt = now,
        };

        // ticket ID
        var ticketId = ticket.Id;

        var comment = new TicketComment
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            Content = command.CommentContent,
            CreatedById = userId,
            CreatedAt = now,
            IsInternal = false,
        };

        var attachments = new List<TicketAttachment>();

        var uploadedStorageKeys = new List<string>();

        try
        {
            foreach (var uploadedFile in command.Attachments)
            {
                var attachmentId = Guid.NewGuid();

                await using var stream = uploadedFile.OpenReadStream();

                var storageKey = await _attachmentStorage.UploadAsync(
                    attachmentId,
                    stream,
                    cancellationToken);

                uploadedStorageKeys.Add(storageKey);

                var attachment = new TicketAttachment
                {
                    Id = attachmentId,
                    TicketCommentId = comment.Id,
                    FileName = uploadedFile.FileName,
                    ContentType = uploadedFile.ContentType,
                    Size = uploadedFile.Length,
                    StorageKey = storageKey,
                    UploadedById = userId,
                    UploadedAt = now,
                };

                attachments.Add(attachment);
            }

            // Ticket repository
            await _ticketRepository.AddAsync(
                ticket,
                comment,
                attachments,
                cancellationToken);

        }
        catch
        {
            foreach (var storageKey in uploadedStorageKeys)
            {
                try
                {
                    await _attachmentStorage.DeleteAsync(
                        storageKey,
                        cancellationToken);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogError(
                        cleanupException,
                        "Failed to clean up uploaded attachment: {StorageKey}",
                        storageKey);
                }
            }

            throw;
        }

        // Successful log
        _logger.LogInformation("Ticket created successfully: {ticket}" +
            "by user: {userId}.",
            ticketId,
            userId);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new TicketCreatedEvent(
                userId,
                ticketId,
                now),
            cancellationToken);

        return new CreateTicketResponse(ticketId);
    }
}
