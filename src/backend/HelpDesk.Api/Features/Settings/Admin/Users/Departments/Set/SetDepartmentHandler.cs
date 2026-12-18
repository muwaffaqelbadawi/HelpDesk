using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Departments.Set;

public sealed class SetDepartmentHandler
    : ICommandHandler<SetDepartmentCommand, SetDepartmentResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetDepartmentHandler> _logger;

    public SetDepartmentHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetDepartmentHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetDepartmentResponse> HandleAsync(
        SetDepartmentCommand command,
        CancellationToken cancellationToken)
    {
        // updater ID
        var updaterUserId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // Department ID
        var departmentId = command.DepartmentId;

        // update department
        var updatedUserDepartmentRows = await _userRepository.UpdateDepartmentAsync(
            userId,
            departmentId,
            cancellationToken);

        if (updatedUserDepartmentRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the department because the user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        // updated by user
        var updatedUserRows = await _userRepository.UpdateByIdAsync(
            userId,
            updaterUserId,
            cancellationToken);

        if (updatedUserRows == 0)
        {
            throw new UserNotFoundException();
        }

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new DepartmentSetEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} Department changed successfully",
            userId);

        return new SetDepartmentResponse();
    }
}
