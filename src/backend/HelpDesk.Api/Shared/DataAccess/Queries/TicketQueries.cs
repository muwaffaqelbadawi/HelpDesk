using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.TicketStatuses;
using HelpDesk.Shared.DataAccess.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Queries;

public static class TicketQueries
{
    public static IQueryable<AdminTicketData> SelectAdminTicketData(
        this IQueryable<Ticket> query)
    {
        return query.Select(t => new AdminTicketData
        {
            Id = t.Id,
            Number = t.Number,
            Title = t.Title,
            Subject = t.Subject,

            Status = t.Status != null
                ? t.Status.Name
                : null,

            Priority = t.Priority != null
                ? t.Priority.Name
                : null,

            AssignedById = t.AssignedById,

            AssignedByName = t.AssignedBy == null || t.AssignedBy.Employee == null
                ? null
                : t.AssignedBy.Employee.FullEnName,

            AssignedToId = t.AssignedToId,

            AssignedToName = t.AssignedTo == null || t.AssignedTo.Employee == null
                ? null
                : t.AssignedTo.Employee.FullEnName,

            AssignedAt = t.AssignedAt,
            RowVersion = t.RowVersion
        });
    }

    public static IQueryable<TicketData> SelectTicketData(
        this IQueryable<Ticket> query)
    {
        return query.Select(t => new TicketData
        {
            Id = t.Id,
            Number = t.Number,
            Title = t.Title,
            Subject = t.Subject,

            StatusId = t.StatusId,

            StatusName = t.Status != null
                ? t.Status.Name
                : null,

            PriorityId = t.PriorityId,

            PriorityName = t.Priority != null
                ? t.Priority.Name
                : null,

            DepartmentId = t.DepartmentId,

            DepartmentName = t.Department != null
                ? t.Department.Name
                : null,

            CreatedById = t.CreatedById,

            CreatedByName = t.CreatedBy == null || t.CreatedBy.Employee == null
                ? string.Empty
                : t.CreatedBy.Employee.FullEnName ?? string.Empty,

            CreatedAt = t.CreatedAt,
            RowVersion = t.RowVersion
        });
    }

    public static async Task<TicketSummaryData> SelectTicketSummaryData(
        this IQueryable<Ticket> query,
        CancellationToken cancellationToken)
    {
        return await query
            .GroupBy(_ => 1)
            .Select(g => new TicketSummaryData
            {
                TotalTickets = g.Count(),
                OpenTickets = g.Sum(t => t.StatusId == TicketStatusIds.Open ? 1 : 0),
                ClosedTickets = g.Sum(t => t.StatusId == TicketStatusIds.Closed ? 1 : 0),
                AssignedTickets = g.Sum(t => t.StatusId == TicketStatusIds.Assigned ? 1 : 0),
                InProgress = g.Sum(t => t.StatusId == TicketStatusIds.InProgress ? 1 : 0),
                Pending = g.Sum(t => t.StatusId == TicketStatusIds.Pending ? 1 : 0)
            })
            .FirstOrDefaultAsync(cancellationToken)
                ?? new TicketSummaryData();
    }

    public static IQueryable<TicketAttachmentData> SelectTicketAttachmentData(
        this IQueryable<Ticket> query)
    {
        return query
            .SelectMany(
                t => t.Comments,
                (ticket, comment) => new { ticket, comment })
            .SelectMany(
                x => x.comment.Attachments,
                (x, attachment) => new TicketAttachmentData
                {
                    // Parent ticket
                    Id = x.ticket.Id,
                    CreatedById = x.ticket.CreatedById,
                    AssignedToId = x.ticket.AssignedToId,
                    DepartmentId = x.ticket.DepartmentId,

                    // Attachment
                    AttachmentId = attachment.Id,
                    CommentId = attachment.TicketCommentId,
                    FileName = attachment.FileName,
                    ContentType = attachment.ContentType,
                    Size = attachment.Size,
                    StorageKey = attachment.StorageKey,
                    UploadedById = attachment.UploadedById,
                    UploadedAt = attachment.UploadedAt
                }
            );
    }
}
