namespace HelpDesk.Infrastructure.Extensions;

public static class ApplicationServicesExtension
{
    public static WebApplicationBuilder AddApplicationServices(
        this WebApplicationBuilder builder)
    {
        builder
            .AddApplicationLogging()
            .AddCustomKestrelServices()
            .AddServiceProviderValidation()
            .AddEndpoints()
            .AddSwagger()
            .AddDatabase()
            .AddRedis()
            .AddControllers()
            .AddBackgroundServices()
            .AddIdentityConfiguration()
            .AddJwt()
            .AddUserSession()
            .AddDataProtection()
            .AddAuthentication()
            .AddAuthorization()
            .AddTime()
            .AddHttpResilienceServices()
            .AddRateLimitServices()
            .AddSeeders()
            .AddSuperadmin()
            .AddFeatures()
            .AddEvents()
            .AddEmail()
            .AddCorsOptions()
            .AddDataImporters()
            .AddAttachmentStorage()
            .AddScrutor()
            .AddCommandHandlerBehavior()
            .AddQueryHandlerBehavior()
            .AddOptions()
            .AddLanguages();

        return builder;
    }
}
