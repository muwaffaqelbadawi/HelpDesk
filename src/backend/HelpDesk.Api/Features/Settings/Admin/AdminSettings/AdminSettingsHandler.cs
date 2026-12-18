using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.AdminSettings;

public sealed class AdminSettingsHandler
    : ICommandHandler<AdminSettingsCommand, AdminSettingsResponse>
{
    public Task<AdminSettingsResponse> HandleAsync(
        AdminSettingsCommand command,
        CancellationToken cancellationToken)
    {



        throw new NotImplementedException();
    }
}
