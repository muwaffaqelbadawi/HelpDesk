namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Get;

public sealed record GetTicketStatusQuery(
    Guid UserId,
    Guid TicketId);
