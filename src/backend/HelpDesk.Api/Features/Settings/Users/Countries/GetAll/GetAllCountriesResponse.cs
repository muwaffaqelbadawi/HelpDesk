using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Users.Countries.GetAll;

public sealed record GetAllCountriesResponse(
    IReadOnlyCollection<SeedData> Countries);
