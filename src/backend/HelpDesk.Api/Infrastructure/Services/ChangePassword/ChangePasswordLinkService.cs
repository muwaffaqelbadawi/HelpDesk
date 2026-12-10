using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Cors;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.ChangePassword;

public sealed class ChangePasswordLinkService(
    UserManager<ApplicationUser> userManager,
    IOptions<CorsOptions> options)
        : IChangePasswordLinkService
{
    public async Task<string> BuildAsync(ApplicationUser user)
    {
        var token = await userManager
            .GeneratePasswordResetTokenAsync(user);

        var baseUrl =
            options.Value
                .Origins
                .SingleOrDefault()
                    ?? throw new InvalidOperationException(
                        "baseUrl is not configured.");

        var encodedToken = Uri.EscapeDataString(token);

        return $"{baseUrl.TrimEnd('/')}/auth/change-password?userId={user.Id}&token={encodedToken}";
    }
}
