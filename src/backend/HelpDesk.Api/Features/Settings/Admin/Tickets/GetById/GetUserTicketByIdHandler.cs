using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.GetById;

public sealed class GetUserTicketByIdHandler
    : IQueryHandler<GetUserTicketByIdQuery, GetUserTicketByIdResponse>
{
    private readonly IUserContext _userContext;
    private readonly ITicketReader _ticketReader;
    private readonly ILogger<GetUserTicketByIdHandler> _logger;

    public GetUserTicketByIdHandler(
        IUserContext userContext,
        ITicketReader ticketReader,
        ILogger<GetUserTicketByIdHandler> logger)
    {
        _userContext = userContext;
        _ticketReader = ticketReader;
        _logger = logger;
    }

    public async Task<GetUserTicketByIdResponse> HandleAsync(
        GetUserTicketByIdQuery query,
        CancellationToken cancellationToken)
    {
        var adminId = _userContext.GuidUserId;
        var userId = query.UserId;
        var ticketId = query.TicketId;

        var ticket = await _ticketReader.GetUserTicketByIdAsync(
            userId,
            ticketId,
            cancellationToken);

        _logger.LogInformation(
            "Admin {AdminId} retrieved ticket {TicketId} for user {UserId}",
            adminId,
            ticketId,
            userId);

        return new GetUserTicketByIdResponse(ticket);
    }
}
