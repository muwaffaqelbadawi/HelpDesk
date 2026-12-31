using HelpDesk.Features.Auth.AuthenticatedUser.Get;
using HelpDesk.Features.Auth.ChangePassword.Customer;
using HelpDesk.Features.Auth.ForgotPassword;
using HelpDesk.Features.Auth.Login;
using HelpDesk.Features.Auth.Logout.All;
using HelpDesk.Features.Auth.Logout.Current;
using HelpDesk.Features.Auth.RefreshToken;
using HelpDesk.Features.Auth.ResetPassword.Customer;
using HelpDesk.Features.Auth.RevokeToken;
using HelpDesk.Features.Auth.UserSession.TerminateAll;
using HelpDesk.Infrastructure.Services.Cookies;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.Exceptions;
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
    // Module: "Auth"



    // GET api/auth/me
    [HttpGet("me")]

    // success 200
    [ProducesResponseType<ApiResponse<GetAuthenticatedUserResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogIn)]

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

    public async Task<ActionResult<ApiResponse<GetAuthenticatedUserResponse>>> GetAuthenticatedUser(
        [FromServices] IQueryHandler<GetAuthenticatedUserResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAuthenticatedUserResponse>(
            message: ApiMessages.Login,
            time: dateTimeService,
            data: response));
    }

    // POST api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogIn)]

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

    public async Task<ActionResult<ApiResponse>> Login(
        [FromServices] ICommandHandler<LoginCommand, TokenResult> handler,
        [FromBody] LoginBody body,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            Username: body.Username,
            Password: body.Password,
            StaySignedIn: body.StaySignedIn);

        var token = await handler.HandleAsync(
            command,
            cancellationToken);

        Response.SetTokenCookies(token);

        return Ok(new ApiResponse(
            message: ApiMessages.Login,
            time: dateTimeService));
    }

    // POST api/auth/logout
    [HttpPost("logout")]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogOut)]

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

    public async Task<ActionResult<ApiResponse>> Logout(
        [FromServices] ICommandHandler<LogoutCommand, LogoutResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();

        await handler.HandleAsync(
            command,
            cancellationToken);

        Response.ClearTokenCookies();

        return Ok(new ApiResponse(
            message: ApiMessages.Logout,
            time: dateTimeService));
    }

    // Logout-all

    // success 200
    [HttpPost("logout-all")]
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.LogoutAll)]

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

    public async Task<ActionResult<ApiResponse>> LogoutAll(
        [FromServices] ICommandHandler<LogoutAllCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new LogoutAllCommand();
        await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse(
            message: ApiMessages.LogoutAll,
            time: dateTimeService));
    }

    // Terminate all user sessions
    [HttpPost("terminate-all-other-user-sessions")]

    // success 200
    [ProducesResponseType<ApiResponse<TerminateAllUserSessionsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.TerminateAllOtherSessions)]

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

    public async Task<ActionResult<ApiResponse<TerminateAllUserSessionsResponse>>> TerminateAllUserSessions(
        [FromServices] ICommandHandler<TerminateAllUserSessionsCommand,
            TerminateAllUserSessionsResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new TerminateAllUserSessionsCommand();

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        // Clear cookies
        Response.ClearTokenCookies();

        return Ok(new ApiResponse<TerminateAllUserSessionsResponse>(
            message: ApiMessages.TerminateAllOtherUserSessions,
            time: dateTimeService,
            data: response));
    }

    // Refresh Token
    [HttpPost("refresh-token")]
    [AllowAnonymous]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.RefreshToken)]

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

    public async Task<ActionResult<ApiResponse>> RefreshToken(
        [FromServices] ICommandHandler<RefreshTokenCommand, TokenResult> handler,
        CancellationToken cancellationToken)
    {
        var refreshTokenValue = Request.Cookies["refresh_token"];

        if (string.IsNullOrEmpty(refreshTokenValue))
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: nameof(AuthenticationRequiredException),
                type: $"{Request.Scheme}://{Request.Host}/errors/authentication",
                detail: ApiMessages.AuthenticationRequired);
        }

        var token = await handler.HandleAsync(
            new RefreshTokenCommand(refreshTokenValue),
            cancellationToken);

        // Set new cookies
        Response.SetTokenCookies(token);

        return Ok(new ApiResponse(
           message: ApiMessages.TokenRefreshed,
           time: dateTimeService));
    }

    // Change Password
    [HttpPost("change-password")]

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
        [FromServices] ICommandHandler<CustomerChangePasswordCommand> handler,
        [FromBody] CustomerChangePasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new CustomerChangePasswordCommand(
            body.CurrentPassword,
            body.NewPassword,
            body.ConfirmPassword);

        await handler.HandleAsync(
            command,
            cancellationToken);

        Response.ClearTokenCookies();

        return Ok(new ApiResponse(
           message: ApiMessages.PasswordChanged,
           time: dateTimeService));
    }




    // GET api/auth/forgot-password
    [HttpPost("forgot-password")]
    [AllowAnonymous]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ForgotPassword)]
    public async Task<ActionResult<ApiResponse<ForgotPasswordResponse>>> ForgotPassword(
        [FromServices] ICommandHandler<ForgotPasswordCommand, ForgotPasswordResponse> handler,
        [FromBody] ForgotPasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new ForgotPasswordCommand(body.Email);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<ForgotPasswordResponse>(
           message: ApiMessages.ForgotPassword,
           time: dateTimeService,
           data: response));
    }







    // Revoke token
    [HttpPost("revoke-token")]

    // success 200
    [ProducesResponseType<ApiResponse>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.RevokeToken)]
    public async Task<IActionResult> RevokeTokens(
        [FromServices] ICommandHandler<RevokeTokenCommand> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(
            new RevokeTokenCommand(),
            cancellationToken);

        return Ok(new ApiResponse(
            message: ApiMessages.RevokedTokens,
            time: dateTimeService));
    }

    // Reset Password
    [HttpPost("reset-password")]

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
        [FromServices] ICommandHandler<CustomerResetPasswordCommand> handler,
        [FromServices] IDateTimeService dateTimeService,
        [FromBody] CustomerResetPasswordBody body,
        CancellationToken cancellationToken)
    {
        var command = new CustomerResetPasswordCommand(
            UserId: body.UserId,
            NewPassword: body.NewPassword);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse(
            message: ApiMessages.PasswordReset,
            time: dateTimeService));
    }
}
