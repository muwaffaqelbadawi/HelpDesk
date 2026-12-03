using HelpDesk.Tests.Integration.Fixtures;
using Xunit;

namespace HelpDesk.Tests.Integration.Collections;

[CollectionDefinition(nameof(IntegrationTestCollection))]
public sealed class IntegrationTestCollection
    : ICollectionFixture<HelpDeskApplicationFactory>
{
}
