using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Companies.Set;

public sealed class SetCompanyHandler
    : ICommandHandler<SetCompanyCommand, SetCompanyResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetCompanyHandler> _logger;

    public SetCompanyHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetCompanyHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetCompanyResponse> HandleAsync(
        SetCompanyCommand command,
        CancellationToken cancellationToken)
    {
        // updater ID
        var updaterUserId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // company ID
        var companyId = command.CompanyId;

        // update company
        var updatedUserCompanyRows = await _userRepository.UpdateCompanyAsync(
            userId,
            companyId,
            cancellationToken);

        if (updatedUserCompanyRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the company because the user: {userId} does not have an associated employee record.",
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

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new CompanySetEvent(
                OccurredAt: _dateTimeService.UtcNow),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} company changed successfully",
            userId);

        return new SetCompanyResponse();
    }
}
