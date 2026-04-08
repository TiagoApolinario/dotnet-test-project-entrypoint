using Tsrc.Application.Domain;
using Tsrc.Application.Features;
using Tsrc.Application.Infrastructure.Persistence;
using Tsrc.Tests.Setup;

namespace Tsrc.Tests.Features;

[Collection(nameof(AppIntegrationTestsCollection))]
public sealed class GetStaffMemberQueryTests(
    AppIntegrationTestsService testService)
    : IClassFixture<AppIntegrationTestsService>, IAsyncLifetime
{
    public Task InitializeAsync()
        => testService.InitializeAsync();

    public Task DisposeAsync()
        => testService.DisposeAsync();

    [Fact]
    public async Task WhenStaffMemberExists_ExpectStaffMember()
    {
        // Arrange
        var dbContext = testService.GetRequiredService<AppDbContext>();
        var newStaffMember = new StaffMember
        {
            Id = Guid.NewGuid(),
            Name = "Joe"
        };

        dbContext.StaffMembers.Add(newStaffMember);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        // Act
        var query = new GetStaffMemberQuery(newStaffMember.Id);
        var result = await testService
            .ExecuteAsync<GetStaffMemberQuery, StaffMemberQueryResponseDto?>(
                query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newStaffMember.Id, result.Id);
        Assert.Equal(newStaffMember.Name, result.Name);
    }

    [Fact]
    public async Task WhenStaffMemberDoesNotExists_ExpectNull()
    {
        // Arrange

        // Act
        var query = new GetStaffMemberQuery(Guid.NewGuid());
        var result = await testService
            .ExecuteAsync<GetStaffMemberQuery, StaffMemberQueryResponseDto?>(
                query, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}