using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Tickets.GetAssigned.Admin;

public sealed record GetAssignedTicketsResponse(
    IReadOnlyCollection<TicketData> TicketData);
