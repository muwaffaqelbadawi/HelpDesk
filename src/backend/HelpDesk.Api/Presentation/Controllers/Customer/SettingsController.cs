using HelpDesk.Features.Settings.Users.Countries.Get;
using HelpDesk.Features.Settings.Users.Countries.Set;
using HelpDesk.Features.Settings.Users.FullArName.Get;
using HelpDesk.Features.Settings.Users.FullArName.Set;
using HelpDesk.Features.Settings.Users.FullEnName.Get;
using HelpDesk.Features.Settings.Users.FullEnName.Set;
using HelpDesk.Features.Settings.Users.Languages.Get;
using HelpDesk.Features.Settings.Users.Languages.Set;
using HelpDesk.Features.Settings.Users.PhoneNumbers.Set;
using HelpDesk.Features.Settings.Users.TimeZones.Get;
using HelpDesk.Features.Settings.Users.TimeZones.Set;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Customer;

[ApiController]
[Route("api/me/settings")]
[Authorize]
public sealed class SettingsController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Customer"

    // FullEnName
    // Get
    [HttpGet("get-full-en-name")]
    [ProducesResponseType<ApiResponse<GetFullEnNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetFullEnName)]
    public async Task<ActionResult<ApiResponse<GetFullEnNameResponse>>> GetFullEnName(
        [FromServices] IQueryHandler<GetFullEnNameResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetFullEnNameResponse>(
            message: ApiMessages.FullEnNameRetrieved,
            time: dateTimeService,
            data: result));
    }

    // FullEnName
    // Set
    [HttpPost("set-full-en-name")]
    [ProducesResponseType<ApiResponse<SetFullEnNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetFullEnName)]
    public async Task<ActionResult<ApiResponse<SetFullEnNameResponse>>> SetFullEnName(
        [FromServices] ICommandHandler<SetFullEnNameCommand, SetFullEnNameResponse> handler,
        [FromBody] SetFullEnNameBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetFullEnNameCommand(body.FullEnName);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetFullEnNameResponse>(
            message: ApiMessages.FullArNameSet,
            time: dateTimeService,
            data: result));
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
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetFullArNameResponse>(
            message: ApiMessages.FullArNameRetrieved,
            time: dateTimeService,
            data: result));
    }

    // FirstArName
    // Set
    [HttpPost("set-full-ar-name")]
    [ProducesResponseType<ApiResponse<SetFullArNameResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetFullArName)]
    public async Task<ActionResult<ApiResponse<SetFullArNameResponse>>> SetFullArName(
        [FromServices] ICommandHandler<SetFullArNameCommand, SetFullArNameResponse> handler,
        [FromBody] SetFullArNameBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetFullArNameCommand(body.FullArName);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetFullArNameResponse>(
            message: ApiMessages.FullEnNameSet,
            time: dateTimeService,
            data: result));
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
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllTimeZonesResponse>(
            message: ApiMessages.TimeZonesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // TimeZone
    // Set
    [HttpPut("set-time-zone")]
    [ProducesResponseType<ApiResponse<SetTimeZoneResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetTimeZone)]
    public async Task<ActionResult<ApiResponse<SetTimeZoneResponse>>> SetTimeZone(
        [FromServices] ICommandHandler<SetTimeZoneCommand, SetTimeZoneResponse> handler,
        [FromBody] SetTimeZoneBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetTimeZoneCommand(
            body.TimeZoneId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTimeZoneResponse>(
            message: ApiMessages.UserTimeZoneSet,
            time: dateTimeService,
            data: result));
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
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllLanguagesResponse>(
            message: ApiMessages.LanguagesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Languages
    // Set
    [HttpPut("set-language")]
    [ProducesResponseType<ApiResponse<SetPreferredLanguageResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetLanguage)]
    public async Task<ActionResult<ApiResponse<SetPreferredLanguageResponse>>> SetPreferredLanguage(
        [FromServices] ICommandHandler<SetPreferredLanguageCommand, SetPreferredLanguageResponse> handler,
        [FromBody] SetPreferredLanguageBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetPreferredLanguageCommand(
            body.PreferredLanguageId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetPreferredLanguageResponse>(
            message: ApiMessages.UserPreferredLanguageSet,
            time: dateTimeService,
            data: result));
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
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllCountriesResponse>(
            message: ApiMessages.CountriesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Country
    // Set
    [HttpPut("set-country")]
    [ProducesResponseType<ApiResponse<SetCountryResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetCountry)]
    public async Task<ActionResult<ApiResponse<SetCountryResponse>>> SetCountry(
        [FromServices] ICommandHandler<SetCountryCommand, SetCountryResponse> handler,
        [FromBody] SetCountryBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetCountryCommand(body.CountryId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetCountryResponse>(
            message: ApiMessages.UserCountrySet,
            time: dateTimeService,
            data: result));
    }

    // PhoneNumber
    // Set
    [HttpPut("set-phone-number")]
    [ProducesResponseType<ApiResponse<SetPhoneNumberResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetPhoneNumber)]
    public async Task<ActionResult<ApiResponse<SetPhoneNumberResponse>>> SetPhoneNumber(
        [FromServices] ICommandHandler<SetPhoneNumberCommand, SetPhoneNumberResponse> handler,
        [FromBody] SetPhoneNumberBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetPhoneNumberCommand(body.PhoneNumber);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetPhoneNumberResponse>(
            message: ApiMessages.UserPhoneNumberSet,
            time: dateTimeService,
            data: result));
    }
}
