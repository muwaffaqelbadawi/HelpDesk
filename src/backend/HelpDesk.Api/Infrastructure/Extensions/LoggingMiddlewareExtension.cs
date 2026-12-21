using HelpDesk.Shared.Interfaces;
using Serilog;

namespace HelpDesk.Infrastructure.Extensions;

public static class LoggingMiddlewareExtension
{
    public static WebApplication UseApplicationLogging(
        this WebApplication app)
    {
        var logger = app.Logger;

        // Application started
        app.Lifetime.ApplicationStarted.Register(() =>
            logger.LogInformation("Application started."));

        // Application stopping
        app.Lifetime.ApplicationStopping.Register(() =>
            logger.LogInformation("Application stopping."));

        // Serilog Request
        app.UseSerilogRequestLogging(options =>
            options.EnrichDiagnosticContext = (ctx, httpContext) =>
            {
                var userContext = httpContext.RequestServices
                    .GetRequiredService<IUserContext>();

                ctx.Set(
                    "UserId",
                    userContext.IsAuthenticated
                    ? userContext.UserId
                    : null!);

                ctx.Set(
                    "Username",
                    userContext.IsAuthenticated
                    ? userContext.UserName
                    : null!);

                ctx.Set("Browser", userContext.Browser ?? "Unknown");
                ctx.Set("UserAgent", userContext.UserAgent ?? "Unknown");
                ctx.Set("IPAddress", userContext.IpAddress ?? "Unknown");
                ctx.Set("TraceId", userContext.TraceId);




                ctx.Set("RequestScheme", httpContext.Request.Scheme);
                ctx.Set("RequestHost", httpContext.Request.Host.Value);
                ctx.Set(
                    "ForwardedFor",
                    httpContext.Request.Headers["X-Forwarded-For"].ToString());
                ctx.Set(
                    "ForwardedProto",
                    httpContext.Request.Headers["X-Forwarded-Proto"].ToString());
                ctx.Set(
                    "ForwardedHost",
                    httpContext.Request.Headers["X-Forwarded-Host"].ToString());
                ctx.Set(
                    "RemoteIpAddress",
                    httpContext.Connection.RemoteIpAddress?.ToString());


                var remoteIp = httpContext.Connection.RemoteIpAddress;

                ctx.Set(
                    "RemoteIpAddressFamily",
                    remoteIp?.AddressFamily.ToString());

                ctx.Set(
                    "RemoteIpAddressIsIPv4Mapped",
                    remoteIp?.IsIPv4MappedToIPv6 ?? false);
            });

        return app;
    }
}
