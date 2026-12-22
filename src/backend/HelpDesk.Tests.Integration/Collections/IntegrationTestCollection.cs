using HelpDesk.Fixtures;
using Xunit;

namespace HelpDesk.Collections;

[CollectionDefinition(nameof(IntegrationTestCollection))]
public sealed class IntegrationTestCollection
    : ICollectionFixture<HelpDeskApplicationFactory>
{
}
