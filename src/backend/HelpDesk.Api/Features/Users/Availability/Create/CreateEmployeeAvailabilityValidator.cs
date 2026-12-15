using FluentValidation;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed class CreateEmployeeAvailabilityValidator
    : AbstractValidator<CreateEmployeeAvailabilityCommand>
{
    public CreateEmployeeAvailabilityValidator(IDateTimeService dateTimeService)
    {
        RuleFor(x => x.Status)
            .IsInEnum();

        RuleFor(x => x.Reason)
            .IsInEnum();

        RuleFor(x => x.StartsAt)
            .GreaterThan(dateTimeService.UtcNow);

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt);

        RuleFor(x => x.Message)
            .MaximumLength(1000);
    }
}
