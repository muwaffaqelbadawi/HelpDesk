using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.UserSettings;

public sealed class UserSettingsHandler
    : ICommandHandler<UserSettingsCommand, UserSettingsResponse>
{
    private readonly IUserSettingsRepository _settingsRepository;
    public UserSettingsHandler(
        IUserSettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<UserSettingsResponse> HandleAsync(
        UserSettingsCommand command,
        CancellationToken cancellationToken)
    {
        await _settingsRepository.UpdateAsync(
            command,
            cancellationToken);

        return new UserSettingsResponse();
    }
}
