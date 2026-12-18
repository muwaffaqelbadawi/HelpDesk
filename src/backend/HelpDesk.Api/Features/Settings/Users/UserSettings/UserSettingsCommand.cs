namespace HelpDesk.Features.Settings.Users.UserSettings;

public sealed record UserSettingsCommand(
    Guid UserId,
    Guid? CountryId,
    string? FullArName,
    string? FullEnName,
    Guid? PreferredLanguageId,
    string? PhoneNumber,
    Guid? TimeZoneId);
