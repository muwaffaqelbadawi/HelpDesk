using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Priorities.Get;

public sealed class GetUserTicketPriorityHandler(
    IUserContext userContext,
    ITicketReader ticketReader,
    ILogger<GetUserTicketPriorityHandler> logger)
        : IQueryHandler<GetUserTicketPriorityQuery, GetUserTicketPriorityResponse>
{
    public async Task<GetUserTicketPriorityResponse> HandleAsync(
        GetUserTicketPriorityQuery query,
        CancellationToken cancellationToken)
    {
        // Admin ID
        var adminId = userContext.UserId;
        var userId = query.UserId;
        var ticketId = query.TicketId;

        var priority = await ticketReader
            .GetTicketPriorityNameAsync(
                userId,
                ticketId,
                cancellationToken);

        logger.LogInformation("Ticket: {TicketId} priority of user: {UserId} retrieved by admin: {AdminId}",
            ticketId,
            userId,
            adminId);

        return new GetUserTicketPriorityResponse(priority);
    }
}
