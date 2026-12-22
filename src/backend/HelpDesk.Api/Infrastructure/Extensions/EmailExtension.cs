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

		// Register EmailService as Scoped (depends on IUserContext which is scoped)
		builder.Services.AddScoped<IEmailService, EmailService>();

		// Register EmailTemplateRenderer as a Singleton service
		builder.Services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();

		// Register QueueEmailService as a Singleton service
		builder.Services.AddSingleton<IQueueEmailService, QueueEmailService>();

		return builder;
	}
}

