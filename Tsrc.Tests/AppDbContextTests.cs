using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Tests;

public sealed class AppDbContextTests
{
    [Fact]
    public async Task AppDbContext_Service_Is_Resolvable()
    {
        var services = new ServiceCollection();

        var dbTestsContainer = new DbTestsContainer();

        var connectionString = await dbTestsContainer.StartAsync();

        var applicationConfiguration = new ApplicationConfiguration(connectionString);

        services.AddApplication(applicationConfiguration);

        var serviceProvider = services.BuildServiceProvider();

        var dbContext = serviceProvider
            .GetRequiredService<AppDbContext>();

        Assert.NotNull(dbContext);
    }

    [Fact]
    public async Task DbContext_StaffMembersTable_ShouldBeEmptyInitially()
    {
        var services = new ServiceCollection();

        var dbTestsContainer = new DbTestsContainer();

        var connectionString = await dbTestsContainer.StartAsync();

        var applicationConfiguration = new ApplicationConfiguration(connectionString);

        services.AddApplication(applicationConfiguration);

        var serviceProvider = services.BuildServiceProvider();

        var dbContext = serviceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        var result = await dbContext
            .StaffMembers
            .CountAsync();

        Assert.Equal(0, result);
    }
}