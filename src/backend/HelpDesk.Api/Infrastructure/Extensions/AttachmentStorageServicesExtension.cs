using HelpDesk.Infrastructure.Services.ExternalStorage;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class AttachmentStorageServicesExtension
{
	public static WebApplicationBuilder AddAttachmentStorage(
	   this WebApplicationBuilder builder)
	{
		// Register the AttachmentStorage as a scoped service
		builder.Services.AddScoped<IAttachmentStorage, AttachmentStorage>();

		return builder;
	}
}
