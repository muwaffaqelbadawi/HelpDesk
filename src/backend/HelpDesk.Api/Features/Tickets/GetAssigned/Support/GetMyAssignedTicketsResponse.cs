using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Tickets.GetAssigned.Support;

public sealed record class GetMyAssignedTicketsResponse(
    IReadOnlyCollection<TicketData> TicketData);
