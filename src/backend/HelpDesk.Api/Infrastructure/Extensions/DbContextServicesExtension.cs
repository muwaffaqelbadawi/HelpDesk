using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Services.SQLServerSequence;
using HelpDesk.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Extensions;

public static class DbContextServicesExtension
{
    public static WebApplicationBuilder AddDBConfigs(
        this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration
            .GetConnectionString("AppDBConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'AppDBConnection' is not configured.");
        }

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlServerOptions =>
                {
                    sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }
            );

            if (builder.Environment.IsDevelopment())
            {
                //options.LogTo(
                //    Console.WriteLine,
                //    LogLevel.Information);

                //options.EnableSensitiveDataLogging();
                //options.EnableDetailedErrors();
            }
        });

        return builder;
    }

    public static WebApplicationBuilder AddDBServices(
        this WebApplicationBuilder builder)
    {
        // Register NumberingService as a scoped service
        builder.Services.AddScoped<INumberingService, NumberingService>();

        return builder;
    }

    public static WebApplicationBuilder AddDatabase(
        this WebApplicationBuilder builder)
    {
        builder
            .AddDBConfigs()
            .AddDBServices();

        return builder;
    }
}
