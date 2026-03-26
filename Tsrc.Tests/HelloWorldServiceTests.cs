using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application;

namespace Tsrc.Tests;

public sealed class HelloWorldServiceTests
{
    [Fact]
    public void Echo_ReturnsHelloWorld()
    {
        // Create new service collection (DI container)
        var services = new ServiceCollection();

        // Register the Application project
        services.AddApplication();

        // Build service provider
        var serviceProvider = services.BuildServiceProvider();

        // Get a HelloWorldService instance
        var helloWorldService = serviceProvider
            .GetRequiredService<HelloWorldService>();

        // Call the GetMessage method from the HelloWorldService
        var result = helloWorldService.GetMessage();

        // Assert result
        Assert.Equal("Hello, World!", result);
    }

    [Fact]
    public async Task Test_Db_Initialization()
    {
        var db = new DbTestsContainer();
        var connectionString = await db.StartAsync();
        Assert.NotNull(connectionString);
    }
}