using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Sectors.Set;

public sealed class SetSectorHandler
    : ICommandHandler<SetSectorCommand, SetSectorResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetSectorHandler> _logger;

    public SetSectorHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetSectorHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetSectorResponse> HandleAsync(
        SetSectorCommand command,
        CancellationToken cancellationToken)
    {
        // updater ID
        var updaterUserId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // Sector ID
        var sectorId = command.SectorId;

        // Update sector
        var updatedUserSectorRows = await _userRepository.UpdateSectorAsync(
            userId,
            sectorId,
            cancellationToken);

        if (updatedUserSectorRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the sector because the user: {userId} does not have an associated employee record.",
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
            @event: new SectorSetEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} Sector changed successfully",
            userId);

        return new SetSectorResponse();
    }
}
