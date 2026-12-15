using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Infrastructure.Middleware;

public sealed class ApiAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = ApiContentTypes.ApplicationProblemJson;

            await context.Response.WriteAsJsonAsync(
                value: new ProblemDetails
                {
                    Type = $"{context.Request.Scheme}://{context.Request.Host}/errors/forbidden",
                    Title = nameof(ForbiddenException),
                    Status = context.Response.StatusCode,
                    Detail = ApiExceptionMessages.Forbidden,
                    Instance = context.Request.Path,
                    Extensions =
                    {
                        ["traceId"] = context.TraceIdentifier,
                    }
                },
                cancellationToken: context.RequestAborted
            );

            return;
        }

        await _defaultHandler.HandleAsync(
            next,
            context,
            policy,
            authorizeResult);
    }
}
