using HelpDesk.Features.Users.GetMy;
using HelpDesk.Features.Users.UpdateMy;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Customer;

[ApiController]
[Route("api/users/me")]
[Authorize]
public sealed class UserController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Customer"

    // Get
    [HttpGet]

    // 200 success
    [ProducesResponseType<ApiResponse<GetMyAccountResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserAccount)]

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

    public async Task<ActionResult<ApiResponse<GetMyAccountResponse>>> GetMytUserAccount(
        [FromServices] IQueryHandler<GetMyAccountResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetMyAccountResponse>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Update
    [HttpPut]

    // 200 success
    [ProducesResponseType<ApiResponse<UpdateMyAccountResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserAccount)]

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

    public async Task<ActionResult<ApiResponse<UpdateMyAccountResponse>>> UpdateMyUserAccount(
        [FromServices] ICommandHandler<UpdateMyAccountCommand, UpdateMyAccountResponse> handler,
        [FromBody] UpdateMyAccountBody body,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMyAccountCommand(
            UserName: body.UserName,
            Email: body.Email,
            FullEnName: body.FullEnName,
            FullArName: body.FullArName,
            UserRowVersion: body.UserRowVersion,
            EmployeeRowVersion: body.EmployeeRowVersion);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<UpdateMyAccountResponse>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: response));
    }
}
