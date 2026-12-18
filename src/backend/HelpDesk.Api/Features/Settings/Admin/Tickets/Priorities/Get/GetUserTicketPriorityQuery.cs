namespace HelpDesk.Features.Settings.Admin.Tickets.Priorities.Get;

public sealed record GetUserTicketPriorityQuery(
    Guid UserId,
    Guid TicketId);
