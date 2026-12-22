namespace HelpDesk.Shared.Interfaces;

public interface IStoragePathResolver
{
	string CountriesFile { get; }

	string TimeZonesFile { get; }

	string AttachmentsDirectory { get; }

	string EmailTemplatesDirectory { get; }
}
