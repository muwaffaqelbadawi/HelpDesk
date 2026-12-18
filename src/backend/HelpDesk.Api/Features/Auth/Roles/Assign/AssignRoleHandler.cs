using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.Roles.Assign;

public sealed class AssignRoleHandler : ICommandHandler<AssignRoleCommand>
{
    private readonly IUserContext _userContext;
    private readonly IRolesRepository _rolesRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<AssignRoleHandler> _logger;

    public AssignRoleHandler(
        IUserContext userContext,
        IRolesRepository rolesRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<AssignRoleHandler> logger)
    {
        _userContext = userContext;
        _rolesRepository = rolesRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task HandleAsync(
        AssignRoleCommand command,
        CancellationToken cancellationToken)
    {
        // admin
        var currentUserId = _userContext.GuidUserId;

        // Assigned Role
        var roleId = command.RoleId;

        // AssignedTo user
        var userId = command.UserId;

        // now
        var now = _dateTimeService.UtcNow;

        // if the user has roles update them
        var rows = await _rolesRepository.UpdateAsync(
            currentUserId,
            userId,
            roleId,
            now,
            cancellationToken);

        if (rows == 0)
        {
            var newRole = new ApplicationUserRole
            {
                UserId = userId,
                RoleId = roleId,
                AssignedAt = now,
                AssignedById = currentUserId
            };

            await _rolesRepository.AddAsync(
                newRole,
                cancellationToken);
        }

        // Successful log
        _logger.LogInformation(
            "Admin {AdminId} assigned role {Role} to user {UserId}",
            currentUserId,
            roleId,
            userId);

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new RoleAssignedEvent(
                RoleId: roleId,
                OccurredAt: now),
            cancellationToken: cancellationToken);
    }
}
