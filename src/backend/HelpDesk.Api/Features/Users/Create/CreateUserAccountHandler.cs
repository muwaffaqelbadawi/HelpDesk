using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.UserStatuses;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Create;

public sealed class CreateUserAccountHandler
    : ICommandHandler<CreateUserAccountCommand, CreateUserAccountResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly ITemporaryPasswordGenerator _passwordGenerator;
    private readonly INumberingService _numberingService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IChangePasswordLinkService _changePasswordLinkService;
    private readonly IChangePasswordLinkExpirationService _changePasswordLinkExpirationService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<CreateUserAccountHandler> _logger;

    public CreateUserAccountHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IUserReader userReader,
        ITemporaryPasswordGenerator passwordGenerator,
        INumberingService numberingService,
        IDateTimeService dateTimeService,
        IChangePasswordLinkService changePasswordLinkService,
        IChangePasswordLinkExpirationService changePasswordLinkExpirationService,
        IDomainEventDispatcher dispatcher,
        ILogger<CreateUserAccountHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _userReader = userReader;
        _passwordGenerator = passwordGenerator;
        _numberingService = numberingService;
        _dateTimeService = dateTimeService;
        _changePasswordLinkService = changePasswordLinkService;
        _changePasswordLinkExpirationService = changePasswordLinkExpirationService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<CreateUserAccountResponse> HandleAsync(
        CreateUserAccountCommand command,
        CancellationToken cancellationToken)
    {
        // admin-initiated
        var currentUserId = _userContext.GuidUserId;

        // Numbering service
        var employeeNumber = await _numberingService.GetNextEmployeeNumberAsync(
            cancellationToken);

        var now = _dateTimeService.UtcNow;

        // Create a new employee
        var employee = new Employee
        {
            Number = employeeNumber,
            FullEnName = command.FullEnName,
            FullArName = command.FullArName,
            CreatedById = currentUserId,
            CreatedAt = now,
        };

        // Create a new user
        var user = new ApplicationUser
        {
            UserName = command.UserName,
            Email = command.Email,
            Employee = employee,
            StatusId = UserStatusIds.Active,
            MustResetPassword = true,
            CreatedById = currentUserId,
            CreatedAt = now,
        };

        var tempPassword = _passwordGenerator.Generate();

        // User repo
        await _userRepository.AddAsync(
            user: user,
            employee: employee,
            tempPassword: tempPassword,
            cancellationToken: cancellationToken);

        // user ID
        var userId = user.Id;

        // User reader
        var userAccountData = await _userReader.GetByIdAsync(
            userId: userId,
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User {user} created successfully",
            userId);

        var username = user.UserName;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["username"] = ["The entered username is invalid."]
                });
        }

        var email = user.Email;

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(
                errors: new()
                {
                    ["email"] = ["The entered email is invalid."]
                });
        }

        // change password link
        var changePasswordLink = await _changePasswordLinkService.BuildAsync(user);

        var linkExpiration = _changePasswordLinkExpirationService.ExpiresAt();

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new UserAccountCreatedEvent(
                userId,
                username,
                email,
                tempPassword,
                changePasswordLink,
                linkExpiration,
                now),
            cancellationToken: cancellationToken);

        return new CreateUserAccountResponse(userAccountData);
    }
}
