namespace HelpDesk.Features.Tickets.Attachments.Get;

public sealed record GetTicketAttachmentQuery(
    Guid TicketId,
    Guid AttachmentId);
