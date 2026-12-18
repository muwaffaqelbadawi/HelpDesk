using HelpDesk.Shared.DataAccess.Readers;
using HelpDesk.Shared.DataAccess.Repositories;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class UserServicesExtension
{
    public static IServiceCollection AddUserServices(
        this IServiceCollection services)
    {
        // Register UserRepository as scoped service
        services.AddScoped<IUserRepository, UserRepository>();

        // Register UserReader as scoped service
        services.AddScoped<IUserReader, UserReader>();

        // Register UserSettingsRepository as scoped service
        services.AddScoped<IUserSettingsRepository, UserSettingsRepository>();

        return services;
    }
}
