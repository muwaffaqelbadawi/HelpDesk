using HelpDesk.Features.Settings.Users.Countries.GetAll;
using HelpDesk.Features.Settings.Users.Countries.Set;
using HelpDesk.Features.Settings.Users.FullArName.Get;
using HelpDesk.Features.Settings.Users.FullArName.Set;
using HelpDesk.Features.Settings.Users.FullEnName.Get;
using HelpDesk.Features.Settings.Users.FullEnName.Set;
using HelpDesk.Features.Settings.Users.Languages.GetAll;
using HelpDesk.Features.Settings.Users.Languages.Set;
using HelpDesk.Features.Settings.Users.PhoneNumbers.Set;
using HelpDesk.Features.Settings.Users.TimeZones.GetAll;
using HelpDesk.Features.Settings.Users.TimeZones.Set;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Customer;

[ApiController]
[Route("api/me")]
[Authorize]
public sealed class SettingsController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Customer"
    // Module: "Settings"

    // 1- Retrieve user full English name
    // GET api/me/full-en-name
    [HttpGet("full-en-name")]

    // success 200
    [ProducesResponseType<ApiResponse<GetFullEnNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetFullEnName)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetFullEnNameResponse>>> GetFullEnName(
        [FromServices] IQueryHandler<GetFullEnNameResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetFullEnNameResponse>(
            message: ApiMessages.FullEnNameRetrieved,
            time: dateTimeService,
            data: response));
    }

    // FullEnName
    // Update
    [HttpPut("full-en-name")]
    [ProducesResponseType<ApiResponse<SetFullEnNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserFullEnName)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<SetFullEnNameResponse>>> UpdateUserFullEnName(
        [FromServices] ICommandHandler<SetFullEnNameCommand, SetFullEnNameResponse> handler,
        [FromBody] SetFullEnNameBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetFullEnNameCommand(body.FullEnName);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetFullEnNameResponse>(
            message: ApiMessages.FullEnNameUpdated,
            time: dateTimeService,
            data: response));
    }

    // FirstArName
    // Get
    [HttpGet("get-full-ar-name")]
    [ProducesResponseType<ApiResponse<GetFullArNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetFullArName)]


    public async Task<ActionResult<ApiResponse<GetFullArNameResponse>>> GetFullArName(
        [FromServices] IQueryHandler<GetFullArNameResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetFullArNameResponse>(
            message: ApiMessages.FullArNameRetrieved,
            time: dateTimeService,
            data: response));
    }

    // FirstArName
    // Update
    [HttpPut("full-ar-name")]
    [ProducesResponseType<ApiResponse<SetFullArNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserFullArName)]


    public async Task<ActionResult<ApiResponse<SetFullArNameResponse>>> UpdateUserFullArName(
        [FromServices] ICommandHandler<SetFullArNameCommand, SetFullArNameResponse> handler,
        [FromBody] SetFullArNameBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetFullArNameCommand(body.FullArName);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetFullArNameResponse>(
            message: ApiMessages.FullArNameUpdated,
            time: dateTimeService,
            data: response));
    }

    // TimeZone
    // Get
    [HttpGet("get-time-zones")]
    [ProducesResponseType<ApiResponse<GetAllTimeZonesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllTimeZones)]


    public async Task<ActionResult<ApiResponse<GetAllTimeZonesResponse>>> GetAllTimeZones(
        [FromServices] IQueryHandler<GetAllTimeZonesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllTimeZonesResponse>(
            message: ApiMessages.TimeZonesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // TimeZone
    // Set
    [HttpPut("time-zone")]
    [ProducesResponseType<ApiResponse<SetTimeZoneResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserTimeZone)]
    public async Task<ActionResult<ApiResponse<SetTimeZoneResponse>>> SetTimeZone(
        [FromServices] ICommandHandler<SetTimeZoneCommand, SetTimeZoneResponse> handler,
        [FromBody] SetTimeZoneBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetTimeZoneCommand(body.TimeZoneId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTimeZoneResponse>(
            message: ApiMessages.UserTimeZoneUpdated,
            time: dateTimeService,
            data: response));
    }

    // Languages
    // Get
    [HttpGet("get-languages")]
    [ProducesResponseType<ApiResponse<GetAllLanguagesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllLanguages)]
    public async Task<ActionResult<ApiResponse<GetAllLanguagesResponse>>> GetAllLanguages(
        [FromServices] IQueryHandler<GetAllLanguagesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllLanguagesResponse>(
            message: ApiMessages.LanguagesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Languages
    // Set
    [HttpPut("language")]
    [ProducesResponseType<ApiResponse<SetUserLanguageResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserLanguage)]
    public async Task<ActionResult<ApiResponse<SetUserLanguageResponse>>> SetPreferredLanguage(
        [FromServices] ICommandHandler<SetUserLanguageCommand, SetUserLanguageResponse> handler,
        [FromBody] SetUserLanguageBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetUserLanguageCommand(
            body.PreferredLanguageId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetUserLanguageResponse>(
            message: ApiMessages.UserLanguageUpdated,
            time: dateTimeService,
            data: response));
    }

    // Country
    // Get
    [HttpGet("get-countries")]
    [ProducesResponseType<ApiResponse<GetAllCountriesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllCountries)]



    public async Task<ActionResult<ApiResponse<GetAllCountriesResponse>>> GetAllCountries(
        [FromServices] IQueryHandler<GetAllCountriesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllCountriesResponse>(
            message: ApiMessages.CountriesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // Country
    // Set
    [HttpPut("country")]
    [ProducesResponseType<ApiResponse<SetCountryResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserCountry)]


    public async Task<ActionResult<ApiResponse<SetCountryResponse>>> SetCountry(
        [FromServices] ICommandHandler<SetCountryCommand, SetCountryResponse> handler,
        [FromBody] SetCountryBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetCountryCommand(body.CountryId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetCountryResponse>(
            message: ApiMessages.UserCountryUpdated,
            time: dateTimeService,
            data: response));
    }

    // PhoneNumber
    // Set
    [HttpPut("phone-number")]
    [ProducesResponseType<ApiResponse<SetPhoneNumberResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserPhoneNumber)]
    public async Task<ActionResult<ApiResponse<SetPhoneNumberResponse>>> SetPhoneNumber(
        [FromServices] ICommandHandler<SetPhoneNumberCommand, SetPhoneNumberResponse> handler,
        [FromBody] SetPhoneNumberBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetPhoneNumberCommand(body.PhoneNumber);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetPhoneNumberResponse>(
            message: ApiMessages.UserPhoneNumberUpdated,
            time: dateTimeService,
            data: response));
    }
}
