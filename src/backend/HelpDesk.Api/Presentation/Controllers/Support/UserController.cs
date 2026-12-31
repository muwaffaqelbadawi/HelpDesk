using HelpDesk.Features.Users.Availability.Create;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Support;

[ApiController]
[Route("api/users/me")]
[Authorize]
public sealed class UserController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Support"

    [HttpPost("availability")]
    [Authorize(Policy = ApiPolicies.AvailableUsers)]

    // success 200
    [ProducesResponseType<ApiResponse<CreateEmployeeAvailabilityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.CreateAvailability)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<IActionResult> SetAvailability(
        [FromServices] ICommandHandler<CreateEmployeeAvailabilityCommand, CreateEmployeeAvailabilityResponse> handler,
        [FromBody] CreateEmployeeAvailabilityBody body,
        CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeAvailabilityCommand(
            Status: body.Status,
            Reason: body.Reason,
            StartsAt: body.StartsAt,
            EndsAt: body.EndsAt,
            Message: body.Message);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<CreateEmployeeAvailabilityResponse>(
            message: ApiMessages.AvailabilityCreated,
            time: dateTimeService,
            data: response));
    }
}
