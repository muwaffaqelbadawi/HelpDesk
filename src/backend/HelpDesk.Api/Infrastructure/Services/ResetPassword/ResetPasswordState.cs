using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.ResetPassword;

public sealed class ResetPasswordState(
    IUserContext userContext,
    IUserReader userReader)
        : IResetPasswordState
{
    public async Task<bool> MustResetPasswordAsync(
        CancellationToken cancellationToken)
    {
        return await userReader.GetMustResetPasswordAsync(
            userContext.GuidUserId,
            cancellationToken);
    }
}
