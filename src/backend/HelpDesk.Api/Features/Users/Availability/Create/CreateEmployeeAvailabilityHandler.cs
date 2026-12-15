using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed record class CreateEmployeeAvailabilityHandler
    : ICommandHandler<CreateEmployeeAvailabilityCommand, CreateEmployeeAvailabilityResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<CreateEmployeeAvailabilityHandler> _logger;

    public CreateEmployeeAvailabilityHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<CreateEmployeeAvailabilityHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<CreateEmployeeAvailabilityResponse> HandleAsync(
        CreateEmployeeAvailabilityCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // employee
        var employee = await _userReader.GetEmployeeByUserIdAsync(
            userId,
            cancellationToken);

        if (employee is null)
        {
            _logger.LogWarning(
                "The user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        // read previous availability
        var previousAvailabilityStatus = await _userReader.GetEmployeeAvailabilitiesAsync(
            userId,
            cancellationToken);

        var availability = new EmployeeAvailability
        {
            EmployeeId = employee.Id,
            Status = command.Status,
            Reason = command.Reason,
            StartsAt = command.StartsAt,
            EndsAt = command.EndsAt,
            Message = command.Message
        };

        // update new availability
        await _userRepository.AddEmployeeAvailabilityAsync(
            availability,
            cancellationToken);

        // read new availability
        var newAvailabilityStatus = await _userReader.GetEmployeeAvailabilitiesAsync(
            userId,
            cancellationToken);

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new EmployeeAvailabilityCreatedEvent(
                previousAvailabilityStatus,
                newAvailabilityStatus,
                now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation(
            "User {userId} created employee availability",
            userId);

        // Return response
        return new CreateEmployeeAvailabilityResponse(newAvailabilityStatus);
    }
}
