using HelpDesk.Features.Tickets.Assign;
using HelpDesk.Features.Tickets.GetAll;
using HelpDesk.Features.Tickets.GetById;
using HelpDesk.Features.Tickets.Summary;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Pagination;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.SupperAdmin;

[ApiController]
[Route("api/admin/tickets")]
[Authorize]
public sealed class TicketController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "SuperAdmin"
    // Module: "Tickets"



    // Retrieve all tickets (Ticket summary - dashboard):
    // GET api/admin/tickets
    [HttpGet]
    [Authorize(Policy = "Permission:Tickets.Get")]
    [ProducesResponseType<ApiResponse<TicketSummaryResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.TicketSummary)]
    public async Task<ActionResult<ApiResponse<TicketSummaryResponse>>> TicketSummary(
        [FromServices] IQueryHandler<TicketSummaryQuery, TicketSummaryResponse> handler,
        CancellationToken cancellationToken)
    {
        var query = new TicketSummaryQuery();

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<TicketSummaryResponse>(
            message: ApiMessages.TicketSummary,
            time: dateTimeService,
            data: response));
    }

    // GetAll
    [HttpGet]
    [Authorize(Policy = "Permission:Tickets.Get")]
    [ProducesResponseType<ApiResponse<GetTicketsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllTickets)]
    public async Task<ActionResult<ApiResponse<GetTicketsResponse>>> GetTickets(
        [FromQuery] QueryParameters query,
        [FromServices] IQueryHandler<QueryParameters, GetTicketsResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetTicketsResponse>(
            message: ApiMessages.TicketsRetrieved,
            time: dateTimeService,
            data: response));
    }

    // GetById
    [HttpGet("{ticketId:guid}", Name = nameof(GetByIdTicket))]
    [Authorize(Policy = "Permission:Tickets.Get")]
    [ProducesResponseType<ApiResponse<GetByIdTicketResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetTicketById)]
    public async Task<IActionResult> GetByIdTicket(
        [FromServices] IQueryHandler<GetByIdTicketQuery, GetByIdTicketResponse> handler,
        [FromRoute] Guid ticketId,
        CancellationToken cancellationToken)
    {
        var query = new GetByIdTicketQuery(ticketId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetByIdTicketResponse>(
            message: ApiMessages.TicketRetrieved,
            time: dateTimeService,
            data: response));
    }

    // AssignTicket
    [HttpPost("{userId:guid}/tickets")]
    [Authorize(Policy = "Permission:Tickets.Assign")]
    [ProducesResponseType<ApiResponse<AssignTicketResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.AssignTicket)]
    public async Task<ActionResult<ApiResponse<AssignTicketResponse>>> AssignTicket(
         [FromServices] ICommandHandler<AssignTicketCommand, AssignTicketResponse> handler,
         [FromRoute] Guid userId,
         [FromBody] AssignTicketBody body,
         CancellationToken cancellationToken)
    {
        var command = new AssignTicketCommand(
            UserId: userId,
            TicketId: body.TicketId,
            TicketRowVersion: body.TicketRowVersion);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<AssignTicketResponse>(
            message: ApiMessages.TicketAssigned,
            time: dateTimeService,
            data: response));
    }
}
