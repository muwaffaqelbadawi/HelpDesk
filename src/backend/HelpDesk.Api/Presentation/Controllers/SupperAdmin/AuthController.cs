using HelpDesk.Features.Auth.ChangePassword.Admin;
using HelpDesk.Features.Auth.Modules.GetAll;
using HelpDesk.Features.Auth.Permissions.GetAll;
using HelpDesk.Features.Auth.ResetPassword.Admin;
using HelpDesk.Features.Auth.Roles.Assign;
using HelpDesk.Features.Auth.Roles.Delete;
using HelpDesk.Features.Auth.Roles.GetAll;
using HelpDesk.Features.Auth.Roles.Update;
using HelpDesk.Infrastructure.Services.Cookies;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.SupperAdmin;

[ApiController]
[Route("api/admin/auth")]
[Authorize]
public sealed class AuthController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "SuperAdmin"
    // Module: "Auth"



    // Change user password
    // GET api/admin/auth/users/{userId}/change-password
    [HttpPost("users/{userId:guid}/change-password")]
    [Authorize(Policy = ApiPolicies.ChangePassword)]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ChangePassword)]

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

    public async Task<ActionResult<ApiResponse>> ChangePassword(
        [FromServices] ICommandHandler<AdminChangePasswordCommand> handler,
        [FromRoute] Guid userId,
        [FromBody] AdminChangePasswordBody body,
        CancellationToken cancellationToken)
    {
        // Create command from cookie value
        var command = new AdminChangePasswordCommand(
            userId,
            body.SessionId,
            body.CurrentPassword,
            body.NewPassword,
            body.ConfirmPassword);

        await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse(
           message: ApiMessages.PasswordChanged,
           time: dateTimeService));
    }

    // Reset user password
    // GET api/admin/auth/users/{userId}/reset-password
    [HttpPost("users/{userId:guid}/reset-password")]
    [Authorize(Policy = ApiPolicies.ResetPassword)]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ResetPassword)]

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

    public async Task<ActionResult<ApiResponse>> ResetPassword(
        [FromServices] ICommandHandler<AdminResetPasswordCommand> handler,
        [FromRoute] Guid userId,
        [FromBody] AdminResetPasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new AdminResetPasswordCommand(
            userId,
            body.NewPassword);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse(
            message: ApiMessages.PasswordReset,
            time: dateTimeService));
    }

    // Assign role to user
    // POST api/admin/auth/users/{userId}/roles
    [Authorize(Policy = ApiPolicies.AssignRole)]
    [HttpPost("users/{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.AssignRole)]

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

    public async Task<ActionResult<ApiResponse>> AssignRole(
        [FromServices] ICommandHandler<AssignRoleCommand> handler,
        [FromRoute] Guid userId,
        [FromBody] AssignRoleBody body,
        CancellationToken cancellationToken)
    {
        var command = new AssignRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse(
            message: ApiMessages.RoleAssigned,
            time: dateTimeService));
    }


    // Retrieve user roles
    // GET api/admin/auth/users/{userId}/roles
    [HttpGet("users/{userId:guid}/roles")]
    [Authorize(Policy = ApiPolicies.GetUserRoles)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserRolesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserRoles)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserRolesResponse>>> GetUserRoles(
        [FromServices] IQueryHandler<GetAllUserRolesQuery, GetAllUserRolesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserRolesQuery(userId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserRolesResponse>(
            message: ApiMessages.RolesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Update user role
    // PUT api/admin/auth/users/{userId}/roles
    [Authorize(Policy = ApiPolicies.UpdateUserRole)]
    [HttpPut("users/{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType<ApiResponse<UpdateRoleResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserRole)]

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

    public async Task<ActionResult<ApiResponse<UpdateRoleResponse>>> UpdateUserRole(
         [FromServices] ICommandHandler<UpdateRoleCommand, UpdateRoleResponse> handler,
         [FromRoute] Guid userId,
         [FromBody] UpdateRoleBody body,
         CancellationToken cancellationToken)
    {
        var command = new UpdateRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<UpdateRoleResponse>(
            message: ApiMessages.RoleUpdated,
            time: dateTimeService,
            data: response));
    }

    // Remove user role
    // DELETE api/admin/auth/users/{userId}/roles
    [Authorize(Policy = ApiPolicies.RemoveUserRole)]
    [HttpDelete("users/{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.RemoveUserRole)]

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

    public async Task<IActionResult> RemoveUserRole(
        [FromServices] ICommandHandler<DeleteRoleCommand> handler,
        [FromRoute] Guid userId,
        [FromBody] DeleteRoleBody body,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    // Retrieve user modules:
    // GET api/admin/auth/users/{userId}/modules
    [HttpGet("users/{userId:guid}/modules")]
    [Authorize(Policy = ApiPolicies.GetUserModules)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserModulesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserModules)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserModulesResponse>>> GetUserModules(
        [FromServices] IQueryHandler<GetAllUserModulesQuery, GetAllUserModulesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetAllUserModulesQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserModulesResponse>(
            message: ApiMessages.ModulesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Retrieve user permissions
    // GET api/admin/auth/users/{userId}/permissions
    [HttpGet("users/{userId:guid}/permissions")]
    [Authorize(Policy = ApiPolicies.GetUserPermissions)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserPermissionsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserPermissions)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserPermissionsResponse>>> GetUserPermissions(
        [FromServices] IQueryHandler<GetAllUserPermissionsQuery, GetAllUserPermissionsResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetAllUserPermissionsQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserPermissionsResponse>(
            message: ApiMessages.PermissionsRetrieved,
            time: dateTimeService,
            data: response));
    }
}
