using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Dtos;
using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Importers.Countries.ImportCountries;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.DataImport;

[ApiController]
[Route("import-data")]
public sealed class DataImportController : ControllerBase
{
    [HttpPost("countries")]
    [ProducesResponseType<ApiResponse<ImportResult>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.ImportData)]
    public async Task<ActionResult<ApiResponse<ImportResult>>> ImportCountries(
        [FromServices] ICommandHandler<ImportCountriesCommand, ImportResult> handler,
        [FromServices] IDateTimeService dateTimeService,
        CancellationToken cancellationToken)
    {
        var command = new ImportCountriesCommand();

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<ImportResult>(
            message: ApiMessages.DataImported,
            time: dateTimeService,
            data: response));
    }
}
