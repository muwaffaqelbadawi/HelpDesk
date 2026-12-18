using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public sealed class SetFullArNameHandler
    : ICommandHandler<SetFullArNameCommand, SetFullArNameResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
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

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new SetFullArNameEvent(
                OccurredAt: _dateTimeService.UtcNow),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} FullArName changed successfully",
            userId);

        return new SetFullArNameResponse();
    }
}
