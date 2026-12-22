using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;
using HelpDesk.Infrastructure.Storage;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Extensions;

public static class StorageExtension
{
	public static WebApplicationBuilder AddStorageConfigs(
		this WebApplicationBuilder builder)
	{
		builder.Services.AddOptions<StorageOptions>()
			.Bind(builder.Configuration.GetSection(StorageOptions.SectionName))
			.ValidateOnStart();

		return builder;
	}

	public static WebApplicationBuilder AddStorageServices(
		this WebApplicationBuilder builder)
	{
		builder.Services.AddSingleton<IValidateOptions<StorageOptions>, StorageOptionsValidator>();

		builder.Services.AddSingleton<IStoragePathResolver, StoragePathResolver>();

		return builder;
	}

	public static WebApplicationBuilder AddStorage(
		this WebApplicationBuilder builder)
	{
		builder
			.AddStorageConfigs()
			.AddStorageServices();

		return builder;
	}
}
