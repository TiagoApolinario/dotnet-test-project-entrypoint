using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Tests;

public sealed class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // This connection string is only used for design-time operations (migrations)
        // At runtime, your application will use the actual connection string

        var migrationsAssembly = typeof(AppDbContext).Assembly.GetName().Name;

        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=tsrcapp_dev;Username=postgres;Password=postgres",
            b => b.MigrationsAssembly(migrationsAssembly)
                .MigrationsHistoryTable("__EFMigrationsHistory", "public"));

        return new AppDbContext(optionsBuilder.Options);
    }
}