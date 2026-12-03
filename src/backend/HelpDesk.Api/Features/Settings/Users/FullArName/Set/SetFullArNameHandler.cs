using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public sealed class SetFullArNameHandler
    : ICommandHandler<SetFullArNameCommand, SetFullArNameResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetFullArNameHandler> _logger;

    public SetFullArNameHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetFullArNameHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetFullArNameResponse> HandleAsync(
        SetFullArNameCommand command,
        CancellationToken cancellationToken)
    {
        var userId = _userContext.GuidUserId;

        // FullArName ID
        var fullArName = command.FullArName;

        var userObj = await _userReader.GetUserWithFullArNameAsync(
            userId,
            cancellationToken)
                ?? throw new UserNotFoundException();

        var user = userObj.User;

        // update FullArName
        var updatedUserFullArNameRows = await _userRepository.UpdateFullArNameAsync(
            userId,
            fullArName,
            cancellationToken);

        if (updatedUserFullArNameRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the FullArName because the user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        if (user.Employee is null)
        {
            _logger.LogWarning(
                "Cannot retrieve the FullArName because user {UserId} has no associated employee.",
                user.Id);

            throw new InvalidOperationException(
                "Cannot retrieve the FullArName because the user has no associated employee.");
        }

        if (user.Employee.FullArName is null)
        {
            _logger.LogWarning(
                "Employee associated with user {UserId} has no assigned FullArName.",
                user.Id);

            throw new InvalidOperationException(
                "The employee does not have an assigned FullArName.");
        }

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new SetFullArNameEvent(
                User: user,
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} FullArName changed successfully",
            userId);

        return new SetFullArNameResponse(
            user.Employee.FullArName);
    }
}
