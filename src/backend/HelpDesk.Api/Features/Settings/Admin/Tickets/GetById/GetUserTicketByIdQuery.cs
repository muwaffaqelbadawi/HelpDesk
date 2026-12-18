namespace HelpDesk.Features.Settings.Admin.Tickets.GetById;

public sealed record GetUserTicketByIdQuery(
    Guid UserId,
    Guid TicketId
);
