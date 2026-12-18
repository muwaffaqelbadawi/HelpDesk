using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Users.Languages.GetAll;

public sealed record GetAllLanguagesResponse(
    IReadOnlyCollection<SeedData> Languages);
