using Microsoft.EntityFrameworkCore;
using Tsrc.Application.Features;
using Tsrc.Application.Infrastructure.Persistence;
using Tsrc.Tests.Setup;

namespace Tsrc.Tests.Features;

[Collection(nameof(AppIntegrationTestsCollection))]
public sealed class AddStaffMemberCommandTests(
    AppIntegrationTestsService testService)
    : IClassFixture<AppIntegrationTestsService>, IAsyncLifetime
{
    public Task InitializeAsync()
        => testService.InitializeAsync();

    public Task DisposeAsync()
        => testService.DisposeAsync();

    [Fact]
    public async Task WhenNewStaffMemberIsAdded_ExpectStaffMemberAdded()
    {
        // Arrange

        // Act
        var newStaffMember = new AddStaffMemberCommand("Joe");

        var result = await testService.ExecuteAsync<AddStaffMemberCommand, Guid>(
            newStaffMember,
            CancellationToken.None);

        // Assert
        var dbContext = testService.GetRequiredService<AppDbContext>();

        var dbStaffMember = await dbContext
            .StaffMembers
            .SingleOrDefaultAsync(x => x.Id == result);

        Assert.NotNull(dbStaffMember);
        Assert.Equal(result, dbStaffMember.Id);
        Assert.Equal("Joe", dbStaffMember.Name);
    }
}