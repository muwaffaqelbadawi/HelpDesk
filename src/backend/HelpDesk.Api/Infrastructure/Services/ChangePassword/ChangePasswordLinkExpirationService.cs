using HelpDesk.Infrastructure.Services.ResetPassword;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.ChangePassword;

public sealed class ChangePasswordLinkExpirationService(
    IDateTimeService dateTimeService,
    IOptions<ResetPasswordOptions> resetPasswordOptions)
        : IChangePasswordLinkExpirationService
{
    public string ExpiresAt()
    {
        return dateTimeService.UtcNow
            .Add(resetPasswordOptions.Value.ResetTokenLifetime)
            .ToString("dd MMM yyyy, hh:mm tt zzz");
    }
}
