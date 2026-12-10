using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Tests.Unit.TestData;

public static class TestUser
{
    public static ApplicationUser CreateUserCommand(Guid userId)
    {
        var uniqueId = Guid.NewGuid().ToString("N")[..10];

        return new ApplicationUser
        {
            Id = userId,
            UserName = $"testuser-{uniqueId}",
            Email = $"testuser-{uniqueId}@example.com",
        };
    }
}

