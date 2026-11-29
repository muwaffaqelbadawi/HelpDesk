namespace HelpDesk.Shared.Responses;

public sealed record ApiHealth
{
    public string Status { get; init; } = null!;
}
