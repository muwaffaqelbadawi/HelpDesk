using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Branches.Set;

public sealed class SetBranchHandler
    : ICommandHandler<SetBranchCommand, SetBranchResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetBranchHandler> _logger;

    public SetBranchHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetBranchHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetBranchResponse> HandleAsync(
        SetBranchCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = command.UserId;

        // user branch
        var updatedUserBranchRows = await _userRepository.UpdateBranchAsync(
            userId,
            command.BranchId,
            cancellationToken);

        if (updatedUserBranchRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the branch because the user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        // updated by user
        var updatedUserRows = await _userRepository.UpdateByIdAsync(
            userId,
             _userContext.GuidUserId,
            cancellationToken);

        if (updatedUserRows == 0)
        {
            throw new UserNotFoundException();
        }

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new BranchSetEvent(
                OccurredAt: _dateTimeService.UtcNow),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} branch changed successfully",
            userId);

        return new SetBranchResponse();
    }
}
