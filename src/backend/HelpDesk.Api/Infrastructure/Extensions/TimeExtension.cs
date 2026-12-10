using HelpDesk.Infrastructure.Services.ReferenceData;
using HelpDesk.Infrastructure.Services.Time;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class TimeExtension
{
    public static WebApplicationBuilder AddTimeProvider(
        this WebApplicationBuilder builder)
    {
        // Register TimeProvider as Singleton service
        builder.Services.AddSingleton(TimeProvider.System);

        // Register DateTimeService as Singleton service
        builder.Services.AddSingleton<IDateTimeService, DateTimeService>();

        return builder;
    }

    public static WebApplicationBuilder AddTimeServices(
        this WebApplicationBuilder builder)
    {
        // Register TimeZoneCacheStore as scoped service
        builder.Services.AddScoped<ITimeZoneCacheStore, TimeZoneCacheStore>();

        // Register TimeZoneService as scoped service
        builder.Services.AddScoped<ITimeZoneService, TimeZoneService>();

        return builder;
    }

    public static WebApplicationBuilder AddTime(
        this WebApplicationBuilder builder)
    {
        builder
            .AddTimeProvider()
            .AddTimeServices();

        return builder;
    }
}
