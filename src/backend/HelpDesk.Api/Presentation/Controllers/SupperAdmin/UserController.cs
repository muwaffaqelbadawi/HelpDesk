using HelpDesk.Features.Users.Create;
using HelpDesk.Features.Users.Delete;
using HelpDesk.Features.Users.GetAll;
using HelpDesk.Features.Users.GetById;
using HelpDesk.Features.Users.Update;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Pagination;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.SupperAdmin;

[ApiController]
[Route("api/admin/users")]
[Authorize]
public sealed class UserController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "SuperAdmin"

    // GetAll
    [HttpGet]
    [Authorize(Policy = "Permission:Users.View")]
    [ProducesResponseType<ApiResponse<GetAllUsersResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllUsers)]
    public async Task<ActionResult<ApiResponse<GetAllUsersResponse>>> GetUsersAccount(
        [FromQuery] QueryParameters query,
        [FromServices] IQueryHandler<QueryParameters, GetAllUsersResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUsersResponse>(
            message: ApiMessages.UsersRetrieved,
            time: dateTimeService,
            data: result));
    }

    // GetById
    [HttpGet("{userId:guid}", Name = nameof(GetByIdUserAccount))]
    [Authorize(Policy = "Permission:Users.View")]
    [ProducesResponseType<ApiResponse<GetByIdUserResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserById)]
    public async Task<IActionResult> GetByIdUserAccount(
        [FromServices] IQueryHandler<GetByIdUserQuery, GetByIdUserResponse> handler,
        [FromServices] IDateTimeService dateTimeService,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetByIdUserQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<UserAccountData>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: result.UserAccountData));
    }

    // Create
    [HttpPost]
    [Authorize(Policy = "Permission:Users.Create")]
    [ProducesResponseType<ApiResponse<CreateUserAccountResponse>>(
        statusCode: StatusCodes.Status201Created,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.CreateUser)]
    public async Task<ActionResult<ApiResponse<CreateUserAccountResponse>>> CreateUserAccount(
        [FromServices] ICommandHandler<CreateUserAccountCommand, CreateUserAccountResponse> handler,
        [FromBody] CreateUserAccountBody body,
        CancellationToken cancellationToken)
    {
        var command = new CreateUserAccountCommand(
            UserName: body.UserName,
            Email: body.Email,
            FullEnName: body.FullEnName,
            FullArName: body.FullArName);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        var value = new ApiResponse<CreateUserAccountResponse>(
            message: ApiMessages.UsersCreated,
            time: dateTimeService,
            data: result);

        return CreatedAtRoute(
            routeName: nameof(GetByIdUserAccount),
            routeValues: new { userId = result.UserAccountData.UserId },
            value: value);
    }

    // Update
    [HttpPut("{userId:guid}")]
    [Authorize(Policy = "Permission:Users.Update")]
    [ProducesResponseType<ApiResponse<UpdateUserAccountResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserAccount)]
    public async Task<ActionResult<ApiResponse<UpdateUserAccountResponse>>> UpdateUserAccount(
        [FromServices] ICommandHandler<UpdateUserAccountCommand, UpdateUserAccountResponse> handler,
        [FromServices] IDateTimeService dateTimeService,
        [FromRoute] Guid userId,
        [FromBody] UpdateUserAccountBody body,
        CancellationToken cancellationToken)
    {
        var query = new UpdateUserAccountCommand(
            UserId: userId,
            UserName: body.UserName,
            Email: body.Email,
            FullEnName: body.FullEnName,
            FullArName: body.FullArName,
            UserRowVersion: body.UserRowVersion,
            EmployeeRowVersion: body.EmployeeRowVersion);

        var result = await handler.HandleAsync(query, cancellationToken);

        return Ok(new ApiResponse<UpdateUserAccountResponse>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Delete
    [HttpDelete("{userId:guid}")]
    [Authorize(Policy = "Permission:Users.Delete")]
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.DeleteUser)]
    public async Task<IActionResult> DeleteUserAccount(
        [FromServices] ICommandHandler<DeleteUserAccountCommand> handler,
        [FromBody] DeleteUserAccountBody body,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteUserAccountCommand(
            UserId: userId,
            UserRowVersion: body.UserRowVersion,
            EmployeeRowVersion: body.EmployeeRowVersion);

        await handler.HandleAsync(command, cancellationToken);

        return NoContent();
    }
}
