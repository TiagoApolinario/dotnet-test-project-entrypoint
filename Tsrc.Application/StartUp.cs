using Microsoft.Extensions.DependencyInjection;

namespace Tsrc.Application;

public static class StartUp
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddTransient<HelloWorldService>();
        return services;
    }
}