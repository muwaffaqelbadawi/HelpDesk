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
            .AddLanguages();

        return builder;
    }
}
