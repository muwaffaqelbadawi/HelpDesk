using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Get;

public sealed class GetTicketStatusHandler(
    IUserContext userContext,
    ITicketReader ticketReader,
    ILogger<GetTicketStatusHandler> logger)
        : IQueryHandler<GetTicketStatusQuery, GetTicketStatusResponse>
{
    public async Task<GetTicketStatusResponse> HandleAsync(
        GetTicketStatusQuery query,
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

        return new GetTicketStatusResponse(status);
    }
}
