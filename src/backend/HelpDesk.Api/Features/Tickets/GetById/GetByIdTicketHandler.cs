using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Tickets.GetById;

public sealed class GetByIdTicketHandler(
    ITicketReader ticketReader,
    ILogger<GetByIdTicketHandler> logger)
        : IQueryHandler<GetByIdTicketQuery, GetByIdTicketResponse>
{
    public async Task<GetByIdTicketResponse> HandleAsync(
        GetByIdTicketQuery query,
        CancellationToken cancellationToken)
    {
        var ticketId = query.TicketId;

        var ticketData = await ticketReader.GetByIdAsync(
            ticketId: ticketId,
            cancellationToken: cancellationToken);

        logger.LogInformation("Ticket: {TicketId} is retrieved successfully",
            ticketId);

        return new GetByIdTicketResponse(ticketData);
    }
}
