namespace HelpDesk.Shared.Interfaces;

public interface IResetPasswordState
{
    Task<bool> MustResetPasswordAsync(
        CancellationToken cancellationToken);
}
