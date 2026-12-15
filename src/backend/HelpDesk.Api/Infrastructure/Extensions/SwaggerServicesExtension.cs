namespace HelpDesk.Infrastructure.Extensions;

public static class SwaggerServicesExtension
{
    public static WebApplicationBuilder AddSwagger(
        this WebApplicationBuilder builder)
    {
        builder.Services.AddSwaggerGen();

        return builder;
    }
}
