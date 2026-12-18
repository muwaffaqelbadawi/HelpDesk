using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Pagination;

namespace HelpDesk.Shared.Interfaces;

public interface ITicketReader
{
    // GetAll
    Task<PagedResult<TicketData>> GetAllAsync(
        QueryParameters query,
        CancellationToken cancellationToken);

    // Get Assigned
    Task<IReadOnlyCollection<TicketData>> GetAssignedTicketsAsync(
        CancellationToken cancellationToken);

    // Get my assigned tickets
    Task<IReadOnlyCollection<TicketData>> GetMyAssignedTicketsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // Get
    Task<IReadOnlyCollection<TicketData>> GetAsync(
        string? search,
        int offset,
        int pageSize,
        CancellationToken cancellationToken);

    // Get By ID
    Task<TicketData?> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken);

    // User Ticket By ID
    Task<TicketData?> GetUserTicketByIdAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);

    // My tickets
    Task<IReadOnlyCollection<TicketData>> GetMyTicketsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // New Row
    Task<byte[]> GetNewRowAsync(
        Guid ticketId,
        CancellationToken cancellationToken);

    // State
    Task<(DateTimeOffset? AssignedAt, byte[] RowVersion)> GetStateAsync(
        Guid ticketId,
        CancellationToken cancellationToken);

    // Summary
    Task<TicketSummaryData> GetTicketSummaryAsync(
        CancellationToken cancellationToken);

    // Ticket + Status
    Task<Ticket?> GetTicketWithStatusAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);

    // Status
    Task<string?> GetStatusNameAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);

    // Ticket + Priority
    Task<Ticket?> GetTicketWithPriorityAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);

    // Priority
    Task<string?> GetTicketPriorityNameAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);
}
