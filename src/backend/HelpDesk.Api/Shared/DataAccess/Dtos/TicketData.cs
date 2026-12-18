namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class TicketData
{
    public Guid Id { get; init; }
    public string Number { get; init; } = null!;
    public string Title { get; init; } = null!;
    public string Subject { get; init; } = null!;

    public Guid? StatusId { get; init; }
    public string? StatusName { get; init; } = null!;

    public Guid? PriorityId { get; init; }
    public string? PriorityName { get; init; } = null!;

    public Guid? DepartmentId { get; init; } = null!;
    public string? DepartmentName { get; init; } = null!;

    public Guid CreatedById { get; init; }
    public string CreatedByName { get; init; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
    public byte[]? RowVersion { get; init; }
};
