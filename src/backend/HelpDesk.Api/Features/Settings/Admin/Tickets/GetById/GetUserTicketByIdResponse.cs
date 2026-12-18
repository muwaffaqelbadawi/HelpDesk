using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Admin.Tickets.GetById;

public sealed record GetUserTicketByIdResponse(TicketData? Ticket);
