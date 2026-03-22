using Microsoft.Extensions.DependencyInjection;

namespace Tsrc.Tests;

public sealed class HelloWorldService
{
    public string GetMessage()
        => "Hello, World!";
}

public sealed class HelloWorldServiceTests
{
    [Fact]
    public void Echo_ReturnsHelloWorld()
    {
        // Create new service collection (DI container)
        var services = new ServiceCollection();

        // Register the HelloWorldService
        services.AddTransient<HelloWorldService>();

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
}