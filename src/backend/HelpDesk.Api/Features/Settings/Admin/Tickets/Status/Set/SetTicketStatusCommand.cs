namespace HelpDesk.Features.Settings.Admin.Tickets.Status.Set;

public sealed record SetTicketStatusCommand(
    Guid UserId,
    Guid TicketId,
    Guid StatusId);
