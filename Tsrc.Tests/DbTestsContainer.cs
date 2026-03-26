using Testcontainers.PostgreSql;

namespace Tsrc.Tests;

public sealed class DbTestsContainer
{
    private readonly TimeSpan _containerStartupTimeout = TimeSpan.FromMinutes(3);

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("testdb")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .Build();

    public async Task<string> StartAsync()
    {
        try
        {
            await _container.StartAsync().WaitAsync(_containerStartupTimeout);
            return _container.GetConnectionString();
        }
        catch (TimeoutException)
        {
            throw new TimeoutException("The container did not start within the expected timeout.");
        }
    }
}