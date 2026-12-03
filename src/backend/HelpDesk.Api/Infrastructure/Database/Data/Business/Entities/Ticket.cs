using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Infrastructure.Database.Data.Business.Entities;

public sealed class Ticket
{
    public Guid Id { get; set; }

    // Domain properties
    public string Number { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Subject { get; set; } = null!;

    // Domain link
    public Guid? StatusId { get; set; }
    public TicketStatus? Status { get; set; } = null!;

    // Domain link
    public Guid? PriorityId { get; set; }
    public TicketPriority? Priority { get; set; } = null!;

    // Department
    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    // Creation
    public Guid CreatedById { get; set; }
    public ApplicationUser CreatedBy { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }

    // Assigned By
    public Guid? AssignedById { get; set; }
    public ApplicationUser? AssignedBy { get; set; }

    // Assigned To
    public Guid? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public DateTimeOffset? AssignedAt { get; set; }

    // Update
    public Guid? UpdatedById { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Deletion
    public Guid? DeletedById { get; set; }
    public ApplicationUser? DeletedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    // IsDeleted
    public bool IsDeleted { get; set; }

    // Close
    public Guid? ClosedById { get; set; }
    public ApplicationUser? ClosedBy { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    // Concurrency
    public byte[] RowVersion { get; set; } = null!;


    // Navigation properties

    // Comments
    public ICollection<TicketComment> Comments { get; set; } = [];

    // History
    public ICollection<TicketHistory> Histories { get; set; } = [];
}
