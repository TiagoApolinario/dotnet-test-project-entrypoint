using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Application;

public sealed record ApplicationConfiguration(
    string ConnectionString);

public static class StartUp
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        ApplicationConfiguration configuration)
    {
        services
            .AddDbContext<AppDbContext>(options => { options.UseNpgsql(configuration.ConnectionString); });

        return services;
    }
}