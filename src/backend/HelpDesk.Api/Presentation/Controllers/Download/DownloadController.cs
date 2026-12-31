using HelpDesk.Features.Tickets.Attachments.Get;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Download;

[ApiController]
[Authorize]
public sealed class DownloadController : ControllerBase
{
    // Download ticket attachment
    [HttpGet("api/me/tickets/{ticketId:guid}/attachments/{attachmentId:guid}")]
    [ProducesResponseType<ApiResponse<GetTicketAttachmentResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.DownloadAttachment)]
    public async Task<ActionResult<ApiResponse<GetTicketAttachmentResponse>>> GetTicketAttachment(
        [FromServices] IQueryHandler<GetTicketAttachmentQuery, GetTicketAttachmentResponse> handler,
        [FromRoute] Guid ticketId,
        [FromRoute] Guid attachmentId,
        CancellationToken cancellationToken)
    {
        var query = new GetTicketAttachmentQuery(
            TicketId: ticketId,
            AttachmentId: attachmentId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return File(
            response.Content,
            response.ContentType,
            response.FileName);
    }
}
