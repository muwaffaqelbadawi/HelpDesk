using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace HelpDesk.Infrastructure.Extensions;

public static class ForwardedHeadersExtension
{
    public static WebApplicationBuilder AddForwardedHeaders(
        this WebApplicationBuilder builder)
    {
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor |
                ForwardedHeaders.XForwardedProto |
                ForwardedHeaders.XForwardedHost;

            options.ForwardLimit = 1;

            var trustProxy = builder.Configuration.GetValue<bool>(
                "ForwardedHeaders:TrustProxy");

            if (builder.Environment.IsProduction() || trustProxy)
            {
                var proxyAddress = builder.Configuration[
                    "ForwardedHeaders:KnownProxy"];

                if (!IPAddress.TryParse(proxyAddress, out var knownProxy))
                {
                    throw new InvalidOperationException(
                        "A valid ForwardedHeaders:KnownProxy IP address is required.");
                }

                options.KnownProxies.Add(knownProxy);
            }
        });

        return builder;
    }
}
