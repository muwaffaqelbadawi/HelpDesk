using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Get;

public sealed class GetUserTicketStatusHandler(
    IUserContext userContext,
    ITicketReader ticketReader,
    ILogger<GetUserTicketStatusHandler> logger)
        : IQueryHandler<GetUserTicketStatusQuery, GetUserTicketStatusResponse>
{
    public async Task<GetUserTicketStatusResponse> HandleAsync(
        GetUserTicketStatusQuery query,
        CancellationToken cancellationToken)
    {
        // Admin ID
        var adminId = userContext.UserId;
        var userId = query.TicketId;
        var ticketId = query.TicketId;

        var status = await ticketReader
            .GetStatusNameAsync(
                userId,
                ticketId,
                cancellationToken);

        logger.LogInformation("Ticket: {TicketId} status of user: {TicketId} retrieved by admin: {AdminId}",
            ticketId,
            userId,
            adminId);

        return new GetUserTicketStatusResponse(status);
    }
}
