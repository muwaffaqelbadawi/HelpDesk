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
    [ProducesResponseType<ApiResponse<GetMyAccountResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserAccount)]
    public async Task<ActionResult<ApiResponse<GetMyAccountResponse>>> GetMytUserAccount(
        [FromServices] IQueryHandler<GetMyAccountResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetMyAccountResponse>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Update
    [HttpPut]
    [ProducesResponseType<ApiResponse<UpdateMyAccountResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserAccount)]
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

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<UpdateMyAccountResponse>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: result));
    }
}
