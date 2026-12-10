using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Cors;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.ResetPassword;

public sealed class ResetPasswordLinkService(
    UserManager<ApplicationUser> userManager,
    IOptions<CorsOptions> options)
        : IResetPasswordLinkService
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

        return $"{baseUrl.TrimEnd('/')}/auth/reset-password?userId={user.Id}&token={encodedToken}";
    }
}
