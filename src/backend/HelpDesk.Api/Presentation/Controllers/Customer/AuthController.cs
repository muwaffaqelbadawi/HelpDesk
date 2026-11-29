using HelpDesk.Features.Auth.ChangePassword;
using HelpDesk.Features.Auth.ForgotPassword;
using HelpDesk.Features.Auth.Login;
using HelpDesk.Features.Auth.Logout.All;
using HelpDesk.Features.Auth.Logout.Current;
using HelpDesk.Features.Auth.RefreshToken;
using HelpDesk.Features.Auth.ResetPassword.User;
using HelpDesk.Features.Auth.RevokeToken;
using HelpDesk.Features.Auth.UserSession.TerminateAll;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Customer;

[ApiController]
[Route("api/auth")]
[Authorize]
public sealed class AuthController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Customer"

    // Login
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<LoginResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogIn)]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromServices] ICommandHandler<LoginCommand, LoginResponse> handler,
        [FromBody] LoginBody body,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            Username: body.Username,
            Password: body.Password,
            StaySignedIn: body.StaySignedIn);

        var result = await handler.HandleAsync(command, cancellationToken);

        // Set a new token cookies
        Response.SetTokenCookies(result.Token);

        return Ok(new ApiResponse<LoginResponse>(
            message: ApiMessages.Login,
            time: dateTimeService,
            data: result));
    }

    // Logout
    [HttpPost("logout")]
    [ProducesResponseType<ApiResponse<LogoutResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogOut)]
    public async Task<ActionResult<ApiResponse<LogoutResponse>>> Logout(
        [FromServices] ICommandHandler<LogoutCommand, LogoutResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse<LogoutResponse>(
            message: ApiMessages.Logout,
            time: dateTimeService,
            data: result));
    }

    // Logout-all
    [HttpPost("logout-all")]
    [ProducesResponseType<ApiResponse<LogoutAllResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogoutAll)]
    public async Task<ActionResult<ApiResponse<LogoutAllResponse>>> LogoutAll(
        [FromServices] ICommandHandler<LogoutAllCommand, LogoutAllResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new LogoutAllCommand();

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse<LogoutAllResponse>(
            message: ApiMessages.LogoutAll,
            time: dateTimeService,
            data: result));
    }

    // Terminate all user sessions
    [HttpPost("terminate-all-other-user-sessions")]
    [ProducesResponseType<ApiResponse<TerminateAllUserSessionsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.TerminateAllOtherSessions)]
    public async Task<ActionResult<ApiResponse<TerminateAllUserSessionsResponse>>> TerminateAllUserSessions(
        [FromServices] ICommandHandler<TerminateAllUserSessionsCommand,
            TerminateAllUserSessionsResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new TerminateAllUserSessionsCommand();

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse<TerminateAllUserSessionsResponse>(
            message: ApiMessages.TerminateAllOtherUserSessions,
            time: dateTimeService,
            data: result));
    }

    // Refresh Token
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<RefreshTokenResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.RefreshToken)]
    public async Task<ActionResult<ApiResponse<RefreshTokenResponse>>> RefreshToken(
        [FromServices] ICommandHandler<RefreshTokenCommand, RefreshTokenResponse> handler,
        CancellationToken cancellationToken)
    {
        var refreshTokenValue = Request.Cookies["refresh_token"];

        if (string.IsNullOrEmpty(refreshTokenValue))
        {
            return Unauthorized(
            new
            {
                Message = "No refresh token provided."
            });
        }

        // Create command from cookie value
        var command = new RefreshTokenCommand(refreshTokenValue);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        // Set new cookies
        Response.SetTokenCookies(result.Token);

        return Ok(new ApiResponse<RefreshTokenResponse>(
           message: ApiMessages.TokenRefreshed,
           time: dateTimeService,
           data: result));
    }

    // Change Password
    [HttpPost("change-password")]
    [ProducesResponseType<ApiResponse<ChangePasswordResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ChangePassword)]
    public async Task<IActionResult> ChangePassword(
        [FromServices] ICommandHandler<ChangePasswordCommand, ChangePasswordResponse> handler,
        [FromBody] ChangePasswordBody body,
        CancellationToken cancellationToken)
    {
        // Create command from cookie value
        var command = new ChangePasswordCommand(
            body.CurrentPassword,
            body.NewPassword,
            body.ConfirmPassword);

        var result = await handler.HandleAsync(command, cancellationToken);

        // Overwrite cookies with fresh tokens (keep session alive)
        Response.SetTokenCookies(result.Token);

        return Ok(new ApiResponse<ChangePasswordResponse>(
           message: ApiMessages.PasswordChanged,
           time: dateTimeService,
           data: result));
    }

    // Forgot Password
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ForgetPassword)]
    public async Task<ActionResult<ApiResponse>> ForgotPassword(
        [FromServices] ICommandHandler<ForgotPasswordCommand> handler,
        [FromBody] ForgotPasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new ForgotPasswordCommand(
            UserId: body.UserId,
            Email: body.Email,
            Token: body.Token,
            NewPassword: body.NewPassword,
            ConfirmPassword: body.ConfirmPassword);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse(
           message: ApiMessages.ForgotPassword,
           time: dateTimeService));
    }

    [HttpPost("revoke-token")]
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.RevokeToken)]
    public async Task<IActionResult> RevokeTokens(
        [FromServices] ICommandHandler<RevokeTokenCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new RevokeTokenCommand();

        await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse(
            message: ApiMessages.RevokedTokens,
            time: dateTimeService));
    }

    // Reset Password
    [HttpPost("reset-password")]
    [ProducesResponseType<ApiResponse<ResetPasswordResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ResetPassword)]
    public async Task<ActionResult<ApiResponse<ResetPasswordResponse>>> ResetPassword(
        [FromServices] ICommandHandler<ResetPasswordCommand, ResetPasswordResponse> handler,
        [FromServices] IDateTimeService dateTimeService,
        [FromBody] ResetPasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new ResetPasswordCommand(
            UserId: body.UserId,
            ResetToken: body.ResetToken,
            NewPassword: body.NewPassword,
            ConfirmPassword: body.ConfirmPassword);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<ResetPasswordResponse>(
            message: ApiMessages.PasswordReset,
            time: dateTimeService,
            data: result));
    }
}
