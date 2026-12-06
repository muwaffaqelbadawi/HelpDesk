using HelpDesk.Features.Auth.ResetPassword.Admin;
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

    // ResetPassword
    [HttpPost("users/{userId:guid}/reset-password")]
    [Authorize(Policy = "Permission:Auth.Reset-Password")]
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
