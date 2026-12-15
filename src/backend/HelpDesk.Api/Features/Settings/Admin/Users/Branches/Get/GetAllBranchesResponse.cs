using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Admin.Users.Branches.Get;

public sealed record GetAllBranchesResponse(
    IReadOnlyCollection<SeedData> Branches);
