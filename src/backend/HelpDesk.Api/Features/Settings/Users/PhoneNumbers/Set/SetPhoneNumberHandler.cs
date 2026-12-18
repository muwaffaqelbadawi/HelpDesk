using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.PhoneNumbers.Set;

public sealed class SetPhoneNumberHandler
    : ICommandHandler<SetPhoneNumberCommand, SetPhoneNumberResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetPhoneNumberHandler> _logger;

    public SetPhoneNumberHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetPhoneNumberHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetPhoneNumberResponse> HandleAsync(
        SetPhoneNumberCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // phone number
        var phoneNumber = command.PhoneNumber;

        // user repository
        var rows = await _userRepository.UpdatePhoneNumberAsync(
            userId,
            phoneNumber,
            cancellationToken);

        if (rows == 0)
        {
            throw new UserNotFoundException();
        }

        // --------- Confirm phone number process  ---------

        //var token = await userManager.GenerateChangePhoneNumberTokenAsync(
        //    user,
        //    phoneNumber);

        //await smsSender.SendAsync(
        //    phoneNumber,
        //    $"Your HelpDesk verification code is: {token}",
        //    cancellationToken);

        //var result = await userManager.ChangePhoneNumberAsync(
        //    user,
        //    phoneNumber,
        //    token);

        //if (!result.Succeeded)
        //{
        //    // Handle Identity errors.
        //}

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new PhoneNumberSetEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} Language changed successfully",
            userId);

        return new SetPhoneNumberResponse();
    }
}
