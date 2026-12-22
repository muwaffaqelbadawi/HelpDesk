namespace HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;

public sealed class DataImportStorageOptions
{
    public string CountriesFile { get; init; } = null!;

    public string TimeZonesFile { get; init; } = null!;
}
