using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Infrastructure.Extensions;

public static class DataProtectionExtension
{
    public static WebApplicationBuilder AddDataProtection(
        this WebApplicationBuilder builder)
    {
        // Register link expiration
        builder.Services.Configure<DataProtectionTokenProviderOptions>(
            options => options.TokenLifespan = TimeSpan.FromHours(24));

        return builder;
    }
}
