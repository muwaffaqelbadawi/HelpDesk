using HelpDesk.Infrastructure.Services.Email;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class EmailExtension
{
    public static WebApplicationBuilder AddSmtpConfigs(
       this WebApplicationBuilder builder)
    {
        var smtpSection = builder.Configuration.GetSection("Smtp");

        builder.Services
            .AddOptions<SmtpOptions>()
            .Bind(smtpSection)
            .ValidateOnStart();

        return builder;
    }

    public static WebApplicationBuilder AddEmail(
        this WebApplicationBuilder builder)
    {
        builder.AddSmtpConfigs();

        builder.Services
            .AddOptions<EmailTemplateOptions>()
            .Bind(builder.Configuration.GetSection("Email"))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.TemplatePath),
                "Email:TemplatePath must be configured.")
            .ValidateOnStart();

        // Register SmtpEmailService as Singleton
        builder.Services.AddSingleton<IEmailService, EmailService>();

        // Register EmailTemplateRenderer as Singleton service
        builder.Services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();

        // Register QueueEmailService as Singleton service
        builder.Services.AddSingleton<IQueueEmailService, QueueEmailService>();

        return builder;
    }
}
