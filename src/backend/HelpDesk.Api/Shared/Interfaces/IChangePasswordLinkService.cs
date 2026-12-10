using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Shared.Interfaces;

public interface IChangePasswordLinkService
{
    Task<string> BuildAsync(ApplicationUser user);
}
