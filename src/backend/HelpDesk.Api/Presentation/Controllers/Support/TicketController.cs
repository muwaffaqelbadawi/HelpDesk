using HelpDesk.Features.Tickets.GetAssigned.Admin;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Support;

[ApiController]
[Route("api/me/tickets")]
[Authorize]
public sealed class TicketController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Support"

    [HttpGet("assigned")]
    [Authorize(Policy = "Permission:Tickets.Assigned")]
    [ProducesResponseType<ApiResponse<GetAssignedTicketsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAssignedTickets)]
    public async Task<IActionResult> GetAssignedTickets(
        [FromServices] IQueryHandler<GetAssignedTicketsResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAssignedTicketsResponse>(
            message: ApiMessages.TicketAssigned,
            time: dateTimeService,
            data: response));
    }
}
