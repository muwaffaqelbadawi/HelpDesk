namespace HelpDesk.Features.Settings.Admin.Tickets.Priorities.Get;

public sealed record GetTicketPriorityQuery(
    Guid UserId,
    Guid TicketId);
