using HelpDesk.Features.Users.Availability.Create;
using HelpDesk.Features.Users.Availability.Get;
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
    [Authorize(Policy = ApiPolicies.GetUsers)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllUsersResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllUsers)]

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

    public async Task<ActionResult<ApiResponse<GetAllUsersResponse>>> GetUsersAccount(
        [FromQuery] QueryParameters query,
        [FromServices] IQueryHandler<QueryParameters, GetAllUsersResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUsersResponse>(
            message: ApiMessages.UsersRetrieved,
            time: dateTimeService,
            data: response));
    }

    // GetById
    [HttpGet("{userId:guid}", Name = nameof(GetByIdUserAccount))]
    [Authorize(Policy = ApiPolicies.GetUsers)]

    // success 200
    [ProducesResponseType<ApiResponse<GetByIdUserResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserById)]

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

    public async Task<IActionResult> GetByIdUserAccount(
        [FromServices] IQueryHandler<GetByIdUserQuery, GetByIdUserResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetByIdUserQuery(userId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<UserAccountData>(
            message: ApiMessages.UserRetrieved,
            time: dateTimeService,
            data: response.UserAccountData));
    }

    // Create
    [HttpPost]
    [Authorize(Policy = ApiPolicies.CreateUsers)]

    // success 201
    [ProducesResponseType<ApiResponse<CreateUserAccountResponse>>(
        statusCode: StatusCodes.Status201Created,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.CreateUser)]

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

    public async Task<ActionResult<ApiResponse<CreateUserAccountResponse>>> CreateUserAccount(
        [FromServices] ICommandHandler<CreateUserAccountCommand, CreateUserAccountResponse> handler,
        [FromBody] CreateUserAccountBody body,
        CancellationToken cancellationToken)
    {
        var command = new CreateUserAccountCommand(
            body.UserName,
            body.Email,
            body.FullEnName,
            body.FullArName);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        var response = new ApiResponse<CreateUserAccountResponse>(
            message: ApiMessages.UserCreated,
            time: dateTimeService,
            data: result);

        return CreatedAtRoute(
            routeName: nameof(GetByIdUserAccount),
            routeValues: new
            {
                userId = result.UserId
            },
            value: response);
    }

    // Update
    [HttpPut("{userId:guid}")]
    [Authorize(Policy = ApiPolicies.UpdateUsers)]

    // success 200
    [ProducesResponseType<ApiResponse<UpdateUserAccountResponse>>(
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

    public async Task<ActionResult<ApiResponse<UpdateUserAccountResponse>>> UpdateUserAccount(
        [FromServices] ICommandHandler<UpdateUserAccountCommand, UpdateUserAccountResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] UpdateUserAccountBody body,
        CancellationToken cancellationToken)
    {
        var query = new UpdateUserAccountCommand(
            userId,
            body.UserName,
            body.Email,
            body.FullEnName,
            body.FullArName,
            body.UserRowVersion,
            body.EmployeeRowVersion);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<UpdateUserAccountResponse>(
            message: ApiMessages.UserUpdated,
            time: dateTimeService,
            data: response));
    }

    // Delete
    [HttpDelete("{userId:guid}")]
    [Authorize(Policy = ApiPolicies.DeleteUsers)]

    // success 204
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.DeleteUser)]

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

    public async Task<IActionResult> DeleteUserAccount(
        [FromServices] ICommandHandler<DeleteUserAccountCommand> handler,
        [FromBody] DeleteUserAccountBody body,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteUserAccountCommand(
            userId,
            body.UserRowVersion,
            body.EmployeeRowVersion);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    // Get availability
    [HttpGet("availability")]
    [Authorize(Policy = ApiPolicies.AvailableUsers)]

    // success 200
    [ProducesResponseType<ApiResponse<GetEmployeeAvailabilityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAvailability)]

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

    public async Task<ActionResult<GetEmployeeAvailabilityResponse>> GetAvailability(
        [FromServices] IQueryHandler<GetEmployeeAvailabilityResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetEmployeeAvailabilityResponse>(
            message: ApiMessages.AvailabilityRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Create availability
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

    public async Task<IActionResult> CreateAvailability(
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
