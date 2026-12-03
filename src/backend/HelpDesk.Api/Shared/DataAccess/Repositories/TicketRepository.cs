using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Dtos;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.TicketStatuses;
using HelpDesk.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Repositories;

public sealed class TicketRepository(AppDbContext dbContext) : ITicketRepository
{
    public async Task<int> AssignAsync(
        Guid currentUserId,
        Guid userId,
        Guid ticketId,
        byte[] ticketRowVersion,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .Where(t => t.Id == ticketId
                     && t.RowVersion == ticketRowVersion
                     && t.AssignedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.AssignedById, currentUserId)
                .SetProperty(t => t.AssignedToId, userId)
                .SetProperty(t => t.AssignedAt, now),
            cancellationToken);
    }

    public async Task AddAsync(
        Ticket ticket,
        TicketComment comment,
        List<TicketAttachment> attachments,
        CancellationToken cancellationToken)
    {
        // add ticket
        dbContext.Tickets.Add(ticket);

        // add ticket comment
        dbContext.TicketComments.Add(comment);

        // add ticket comment attachments
        dbContext.TicketAttachments.AddRange(attachments);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddToHistory(
        Guid userId,
        Guid ticketId,
        TicketHistoryType type,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken)
    {
        var ticketHistory = new TicketHistory
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            Type = type,
            UserId = userId,
            Description = type switch
            {
                TicketHistoryType.Created => "Ticket created",
                TicketHistoryType.Updated => "Ticket updated",
                TicketHistoryType.Assigned => "Ticket assigned",
                TicketHistoryType.Closed => "Ticket closed",
                _ => null
            },
            OldValueId = null,
            NewValueId = null,
            OccurredAt = occurredAt
        };

        dbContext.TicketHistories.Add(ticketHistory);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> DeleteAsync(
        Guid userId,
        Guid ticketId,
        byte[] ticketRowVersion,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .Where(t => t.Id == ticketId
                 && t.RowVersion == ticketRowVersion
                 && t.CreatedById == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.DeletedById, userId)
                .SetProperty(t => t.StatusId, TicketStatusIds.Deleted)
                .SetProperty(t => t.DeletedAt, now)
                .SetProperty(t => t.IsDeleted, true),
            cancellationToken);
    }

    public async Task<int> UpdateAsync(
        Guid userId,
        Guid ticketId,
        string ticketTitle,
        string ticketSubject,
        LookupSeed priority,
        LookupSeed status,
        byte[] ticketRowVersion,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .Where(t => t.Id == ticketId
                && t.RowVersion == ticketRowVersion
                && t.CreatedById == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.Title, ticketTitle)
                .SetProperty(t => t.Subject, ticketSubject)
                .SetProperty(t => t.PriorityId, priority.Id)
                .SetProperty(t => t.StatusId, status.Id)
                .SetProperty(t => t.UpdatedById, userId)
                .SetProperty(t => t.UpdatedAt, now),
            cancellationToken);
    }

    // Status
    public async Task<int> UpdateStatusAsync(
        Guid userId,
        Guid ticketId,
        Guid statusId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .Where(e => e.CreatedById == userId
                    && e.Id == ticketId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(e => e.StatusId, statusId),
                cancellationToken);
    }

    // Priority
    public async Task<int> UpdatePriorityAsync(
        Guid userId,
        Guid ticketId,
        Guid priorityId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .Where(e => e.CreatedById == userId
                    && e.Id == ticketId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(e => e.PriorityId, priorityId),
                cancellationToken);
    }
}
