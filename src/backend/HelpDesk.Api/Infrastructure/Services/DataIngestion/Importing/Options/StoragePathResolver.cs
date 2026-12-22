using HelpDesk.Infrastructure.Storage;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;

public sealed class StoragePathResolver(
	IOptions<StorageOptions> options,
	IHostEnvironment environment)
		: IStoragePathResolver
{
	private readonly string _rootPath = Path.GetFullPath(
		options.Value.RootPath,
		environment.ContentRootPath);

	public string CountriesFile =>
		Resolve(options.Value.DataImport.CountriesFile);

	public string TimeZonesFile =>
		Resolve(options.Value.DataImport.TimeZonesFile);

	public string AttachmentsDirectory =>
		Resolve(options.Value.Attachments.Directory);

	public string EmailTemplatesDirectory =>
		Resolve(options.Value.EmailTemplates.Directory);

	private string Resolve(string relativePath)
	{
		if (Path.IsPathRooted(relativePath))
		{
			throw new InvalidOperationException(
				"Storage resource paths must be relative.");
		}

		var fullPath = Path.GetFullPath(relativePath, _rootPath);

		var root = Path.TrimEndingDirectorySeparator(_rootPath)
			+ Path.DirectorySeparatorChar;

		if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(
				"Storage resource path cannot escape the configured root.");
		}

		return fullPath;
	}
}
