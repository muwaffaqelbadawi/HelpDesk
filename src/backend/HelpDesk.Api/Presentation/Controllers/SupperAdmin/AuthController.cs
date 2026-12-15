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

    // Change Password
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

    // ResetPassword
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

    // Roles
    // AssignRole
    [Authorize(Policy = ApiPolicies.AssignRole)]
    [HttpPost("users/{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType<ApiResponse<AssignRoleResponse>>(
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

    public async Task<ActionResult<ApiResponse<AssignRoleResponse>>> AssignRole(
        [FromServices] ICommandHandler<AssignRoleCommand, AssignRoleResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] AssignRoleBody body,
        CancellationToken cancellationToken)
    {
        var command = new AssignRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<AssignRoleResponse>(
            message: ApiMessages.RoleAssigned,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Get
    [HttpGet("users/{userId:guid}/roles")]
    [Authorize(Policy = ApiPolicies.GetRole)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserRolesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetRoles)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserRolesResponse>>> GetAllUserRoles(
        [FromServices] IQueryHandler<GetAllUserRolesQuery, GetAllUserRolesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserRolesQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserRolesResponse>(
            message: ApiMessages.RolesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Update
    [Authorize(Policy = ApiPolicies.UpdateRole)]
    [HttpPatch("users/{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType<ApiResponse<UpdateRoleResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateRole)]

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

    public async Task<ActionResult<ApiResponse<UpdateRoleResponse>>> UpdateRole(
         [FromServices] ICommandHandler<UpdateRoleCommand, UpdateRoleResponse> handler,
         [FromRoute] Guid userId,
         [FromBody] UpdateRoleBody body,
         CancellationToken cancellationToken)
    {
        var command = new UpdateRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<UpdateRoleResponse>(
            message: ApiMessages.RoleUpdated,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Delete
    [Authorize(Policy = ApiPolicies.RemoveRole)]
    [HttpDelete("{userId:guid}/roles")]

    // 200 success
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.DeleteRole)]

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

    public async Task<IActionResult> RemoveRoleAssignment(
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

    // Modules
    // Get
    [HttpGet("users/{userId:guid}/modules")]
    [Authorize(Policy = ApiPolicies.GetModule)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserModulesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetModules)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserModulesResponse>>> GetAllUserModules(
        [FromServices] IQueryHandler<GetAllUserModulesQuery, GetAllUserModulesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserModulesQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserModulesResponse>(
            message: ApiMessages.ModulesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Permissions
    // Get
    [HttpGet("users/{userId:guid}/permissions")]
    [Authorize(Policy = ApiPolicies.GetPermissions)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetAllUserPermissionsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetPermissions)]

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

    public async Task<ActionResult<ApiResponse<GetAllUserPermissionsResponse>>> GetAllUserPermissions(
        [FromServices] IQueryHandler<GetAllUserPermissionsQuery, GetAllUserPermissionsResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserPermissionsQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserPermissionsResponse>(
            message: ApiMessages.PermissionsRetrieved,
            time: dateTimeService,
            data: result));
    }
}
