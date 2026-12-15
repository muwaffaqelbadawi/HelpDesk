using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.GetAssigned.Admin;

public sealed class GetAssignedTicketsHandler(
    IUserContext userContext,
    ITicketReader ticketReader,
    ILogger<GetAssignedTicketsHandler> logger)
        : IQueryHandler<GetAssignedTicketsResponse>
{
    public async Task<GetAssignedTicketsResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var adminId = userContext.UserId;

        var assignedTickets = await ticketReader
            .GetAssignedTicketsAsync(cancellationToken);

        logger.LogInformation("All assigned tickets retrieved successfully by admin {AdminId}",
            adminId);

        return new GetAssignedTicketsResponse(assignedTickets);
    }
}
