using HelpDesk.Features.Auth.ChangePassword.Admin;
using HelpDesk.Features.Auth.ResetPassword.Admin;
using HelpDesk.Infrastructure.Services.Jwt;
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

    // Change Password
    [HttpPost("users/{userId:guid}/change-password")]
    [Authorize(Policy = "Permission:Auth.Update")]
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ChangePassword)]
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
    [Authorize(Policy = "Permission:Auth.Update")]
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ResetPassword)]
    public async Task<ActionResult<ApiResponse>> AdminResetPassword(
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
}
