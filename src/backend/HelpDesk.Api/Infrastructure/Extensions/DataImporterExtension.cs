using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Importers.Countries.ImportCountries;
using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Importers.TimeZones.ImportTimeZones;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Extensions;

public static class DataImporterExtension
{
	public static WebApplicationBuilder AddDataImportOptionsConfigs(
	   this WebApplicationBuilder builder)
	{
		return builder;
	}

	public static WebApplicationBuilder AddDataImportOptions(
		this WebApplicationBuilder builder)
	{
		builder.AddDataImportOptionsConfigs();

		return builder;
	}

	public static WebApplicationBuilder AddDataImporters(
		this WebApplicationBuilder builder)
	{
		builder.AddDataImportOptions();

		// Register CountryImporter as a scoped service
		builder.Services.AddScoped<ICountryImporter, CountryImporter>();

		// Register TimeZonesImporter as a scoped service
		builder.Services.AddScoped<ITimeZonesImporter, TimeZonesImporter>();

		return builder;
	}
}
