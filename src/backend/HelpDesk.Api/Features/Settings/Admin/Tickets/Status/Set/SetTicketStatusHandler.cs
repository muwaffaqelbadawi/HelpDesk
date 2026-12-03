using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Set;

public sealed class SetTicketStatusHandler
    : ICommandHandler<SetTicketStatusCommand, SetTicketStatusResponse>
{
    private readonly IUserContext _userContext;
    private readonly ITicketRepository _ticketRepository;
    private readonly ITicketReader _ticketReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetTicketStatusHandler> _logger;

    public SetTicketStatusHandler(
        IUserContext userContext,
        ITicketRepository ticketRepository,
        ITicketReader ticketReader,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetTicketStatusHandler> logger)
    {
        _userContext = userContext;
        _ticketRepository = ticketRepository;
        _ticketReader = ticketReader;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetTicketStatusResponse> HandleAsync(
        SetTicketStatusCommand command,
        CancellationToken cancellationToken)
    {
        // updater ID
        var updaterId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // ticket ID
        var ticketId = command.TicketId;

        // status ID
        var statusId = command.StatusId;

        var ticket = await _ticketReader.GetTicketWithStatusAsync(
            userId,
            ticketId,
            cancellationToken)
                ?? throw new TicketNotFoundException();

        var user = ticket.CreatedBy;

        // update status status
        var rows = await _ticketRepository.UpdateStatusAsync(
            userId,
            ticketId,
            statusId,
            cancellationToken);

        if (rows == 0)
        {
            _logger.LogWarning(
                "Cannot update the ticket status because the user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        var newStatus = await _ticketReader.GetStatusNameAsync(
            userId,
            ticketId,
            cancellationToken)
                ?? throw new TicketNotFoundException();

        var previousStatus = ticket.Status?.Name;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new TicketStatusSetEvent(
                UpdaterId: updaterId,
                TicketId: ticketId,
                PreviousStatus: previousStatus,
                NewStatus: newStatus,
                User: user,
                OccurredAt: _dateTimeService.UtcNow),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation(
             "Ticket {TicketId} status changed from {PreviousStatus} to {NewStatus} by user {UpdaterId}",
             ticketId,
             previousStatus,
             newStatus ?? "Unassigned",
             updaterId);

        return new SetTicketStatusResponse(newStatus);
    }
}
