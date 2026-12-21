using HelpDesk.Infrastructure.Services.Cors;

namespace HelpDesk.Infrastructure.Extensions;

public static class CorsExtension
{
    public static WebApplicationBuilder AddCorsConfigs(
        this WebApplicationBuilder builder)
    {
        builder.Services
            .AddOptions<CorsOptions>()
            .Bind(builder.Configuration.GetSection("Cors"))
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Name) &&
                    options.Origins is { Length: > 0 } &&
                    options.Origins.All(origin =>
                        !string.IsNullOrWhiteSpace(origin)),
                "Cors configuration must define a policy name and valid origins.")
            .ValidateOnStart();

        return builder;
    }

    public static WebApplicationBuilder AddCorsOptions(
        this WebApplicationBuilder builder)
    {
        builder.AddCorsConfigs();

        var corsOptions = builder.Configuration
            .GetSection("Cors")
            .Get<CorsOptions>()
                ?? throw new InvalidOperationException(
                    "Cors configuration section is missing or invalid.");

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(
                corsOptions.Name,
                policy => policy
                    .WithOrigins(corsOptions.Origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
        });

        return builder;
    }
}
