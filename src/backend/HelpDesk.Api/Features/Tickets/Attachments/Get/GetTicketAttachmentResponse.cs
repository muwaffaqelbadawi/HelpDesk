namespace HelpDesk.Features.Tickets.Attachments.Get;

public sealed record GetTicketAttachmentResponse(
    Stream Content,
    string FileName,
    string ContentType);
