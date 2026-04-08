using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Tests.Setup;

public sealed class AppIntegrationTestsFixture
    : IAsyncLifetime
{
    private readonly ServiceCollection _serviceCollection = [];

    private ServiceProvider _serviceProvider = null!;

    public ServiceProvider GetRequiredServiceProvider()
        => _serviceProvider;

    public async Task InitializeAsync()
    {
        // Initialize Docker DB container
        var dbTestsContainer = new DbTestsContainer();
        var connectionString = await dbTestsContainer.StartAsync();

        // Setup app config
        var applicationConfiguration = new ApplicationConfiguration(connectionString);

        // Setup DI container
        _serviceCollection
            .AddApplication(applicationConfiguration);

        // Initialize Application
        _serviceProvider = _serviceCollection.BuildServiceProvider();

        // Apply EF migrations
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _serviceProvider.DisposeAsync();
    }
}