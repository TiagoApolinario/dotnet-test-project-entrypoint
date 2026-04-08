using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application;
using Tsrc.Application.Common;
using Tsrc.Application.Features;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Tests;

public sealed class AddStaffMemberCommandTests
{
    [Fact]
    public async Task WhenNewStaffMemberIsAdded_ExpectStaffMemberAdded()
    {
        // Arrange
        var services = new ServiceCollection();

        var dbTestsContainer = new DbTestsContainer();

        var connectionString = await dbTestsContainer.StartAsync();

        var applicationConfiguration = new ApplicationConfiguration(connectionString);

        services.AddApplication(applicationConfiguration);

        var serviceProvider = services.BuildServiceProvider();

        var dbContext = serviceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        // Act
        var handler = serviceProvider
            .GetRequiredService<IRequestHandler<AddStaffMemberCommand, Guid>>();

        var newStaffMember = new AddStaffMemberCommand("Joe");

        var result = await handler.HandleAsync(
            newStaffMember,
            CancellationToken.None);

        // Assert
        var dbStaffMember = await dbContext
            .StaffMembers
            .SingleOrDefaultAsync(x => x.Id == result);

        Assert.NotNull(dbStaffMember);
        Assert.Equal(result, dbStaffMember.Id);
        Assert.Equal("Joe", dbStaffMember.Name);
    }
}