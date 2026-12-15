using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.GetAssigned.Support;

public sealed class GetMyAssignedTicketsHandler(
    IUserContext userContext,
    ITicketReader ticketReader,
    ILogger<GetMyAssignedTicketsHandler> logger)
        : IQueryHandler<GetMyAssignedTicketsResponse>
{
    public async Task<GetMyAssignedTicketsResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.GuidUserId;

        var myAssignedTickets = await ticketReader.GetMyAssignedTicketsAsync(
            userId,
            cancellationToken);

        logger.LogInformation("User {UserId} assigned tickets retrieved successfully",
            userId);

        return new GetMyAssignedTicketsResponse(myAssignedTickets);
    }
}
