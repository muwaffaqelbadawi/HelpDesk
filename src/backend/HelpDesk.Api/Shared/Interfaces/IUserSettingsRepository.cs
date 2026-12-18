using HelpDesk.Features.Settings.Users.UserSettings;

namespace HelpDesk.Shared.Interfaces;

public interface IUserSettingsRepository
{
    Task UpdateAsync(
        UserSettingsCommand command,
        CancellationToken cancellationToken);
}
