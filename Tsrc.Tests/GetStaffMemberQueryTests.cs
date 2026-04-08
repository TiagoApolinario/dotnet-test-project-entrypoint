using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application;
using Tsrc.Application.Common;
using Tsrc.Application.Domain;
using Tsrc.Application.Features;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Tests;

public sealed class GetStaffMemberQueryTests
{
    [Fact]
    public async Task WhenStaffMemberExists_ExpectStaffMember()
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

        var newStaffMember = new StaffMember
        {
            Id = Guid.NewGuid(),
            Name = "Joe"
        };

        dbContext.StaffMembers.Add(newStaffMember);

        await dbContext.SaveChangesAsync(CancellationToken.None);

        // Act
        var handler = serviceProvider
            .GetRequiredService<IRequestHandler<GetStaffMemberQuery, StaffMemberQueryResponseDto?>>();

        var query = new GetStaffMemberQuery(newStaffMember.Id);

        var result = await handler.HandleAsync(
            query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newStaffMember.Id, result.Id);
        Assert.Equal(newStaffMember.Name, result.Name);
    }
}