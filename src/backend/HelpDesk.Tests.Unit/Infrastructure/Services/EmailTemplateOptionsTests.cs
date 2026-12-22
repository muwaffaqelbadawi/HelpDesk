using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;
using HelpDesk.Infrastructure.Storage;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace HelpDesk.Tests.Unit.Infrastructure.Services;

public sealed class EmailTemplateOptionsTests
{
	[Fact]
	public void Should_resolve_email_templates_directory()
	{
		var builder = WebApplication.CreateBuilder();

		builder.Configuration["Storage:RootPath"] = Path.GetTempPath();
		builder.Configuration["Storage:EmailTemplates:Directory"] = "templates/email";

		builder.Services.AddSingleton<IStoragePathResolver, StoragePathResolver>();

		builder.Services
			.AddOptions<StorageOptions>()
			.Bind(builder.Configuration.GetSection(StorageOptions.SectionName));

		using var provider = builder.Services.BuildServiceProvider();

		var storagePathResolver = provider.GetRequiredService<IStoragePathResolver>();

		Assert.Equal(
			Path.Combine(
				Path.GetTempPath(),
				"templates",
				"email"),
			storagePathResolver.EmailTemplatesDirectory);
	}
}
