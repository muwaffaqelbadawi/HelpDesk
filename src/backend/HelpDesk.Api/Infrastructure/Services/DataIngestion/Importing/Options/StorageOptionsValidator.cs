using HelpDesk.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;

public sealed class StorageOptionsValidator : IValidateOptions<StorageOptions>
{
	public ValidateOptionsResult Validate(
		string? name,
		StorageOptions options)
	{
		var failures = new List<string>();

		if (string.IsNullOrWhiteSpace(options.RootPath))
		{
			failures.Add("Storage:RootPath is required.");
		}

		if (string.IsNullOrWhiteSpace(options.DataImport.CountriesFile))
		{
			failures.Add("Storage:DataImport:CountriesFile is required.");
		}

		if (string.IsNullOrWhiteSpace(options.DataImport.TimeZonesFile))
		{
			failures.Add("Storage:DataImport:TimeZonesFile is required.");
		}

		if (string.IsNullOrWhiteSpace(options.Attachments.Directory))
		{
			failures.Add("Storage:Attachments:Directory is required.");
		}

		if (string.IsNullOrWhiteSpace(options.EmailTemplates.Directory))
		{
			failures.Add("Storage:EmailTemplates:Directory is required.");
		}

		return failures.Count > 0
			? ValidateOptionsResult.Fail(failures)
			: ValidateOptionsResult.Success;
	}
}
