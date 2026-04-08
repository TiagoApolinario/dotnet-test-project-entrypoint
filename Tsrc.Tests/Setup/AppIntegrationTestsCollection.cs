namespace Tsrc.Tests.Setup;

[CollectionDefinition(nameof(AppIntegrationTestsCollection))]
public class AppIntegrationTestsCollection
    : ICollectionFixture<AppIntegrationTestsFixture>;