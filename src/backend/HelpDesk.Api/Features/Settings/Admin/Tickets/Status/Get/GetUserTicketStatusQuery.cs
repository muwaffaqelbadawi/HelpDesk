namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Get;

public sealed record GetUserTicketStatusQuery(
    Guid UserId,
    Guid TicketId);
