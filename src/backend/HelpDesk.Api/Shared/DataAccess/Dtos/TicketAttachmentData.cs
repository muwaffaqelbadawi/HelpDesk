namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class TicketAttachmentData
{
    // Parent ticket information
    public Guid Id { get; init; }

    public Guid CreatedById { get; init; }

    public Guid? AssignedToId { get; init; }

    public Guid? DepartmentId { get; init; }

    // Attachment information
    public Guid AttachmentId { get; init; }

    public Guid CommentId { get; init; }

    public string FileName { get; init; } = null!;

    public string ContentType { get; init; } = null!;

    public long Size { get; init; }

    public string StorageKey { get; init; } = null!;

    public Guid UploadedById { get; init; }

    public DateTimeOffset UploadedAt { get; init; }
}
