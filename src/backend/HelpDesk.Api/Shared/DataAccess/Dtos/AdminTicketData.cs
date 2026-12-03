namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class AdminTicketData
{
    public Guid Id { get; init; }
    public string Number { get; init; } = null!;
    public string Title { get; init; } = null!;
    public string Subject { get; init; } = null!;
    public string? Status { get; init; } = null!;
    public string? Priority { get; init; } = null!;
    public Guid? AssignedById { get; init; }
    public string? AssignedByName { get; init; }
    public Guid? AssignedToId { get; init; }
    public string? AssignedToName { get; init; }
    public DateTimeOffset? AssignedAt { get; init; }
    public byte[] RowVersion { get; init; } = null!;
}
