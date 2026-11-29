using HelpDesk.Infrastructure.Services.ReferenceData;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class LanguagesExtension
{
    public static WebApplicationBuilder AddLanguages(
        this WebApplicationBuilder builder)
    {
        // Register LanguageCacheStore as scoped service
        builder.Services.AddScoped<ILanguageCacheStore, LanguageCacheStore>();

        return builder;
    }
}
