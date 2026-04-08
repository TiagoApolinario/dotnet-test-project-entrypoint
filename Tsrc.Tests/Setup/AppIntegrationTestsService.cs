using Microsoft.Extensions.DependencyInjection;
using Tsrc.Application.Common;

namespace Tsrc.Tests.Setup;

public class AppIntegrationTestsService(
    AppIntegrationTestsFixture fixture)
{
    private static readonly InvalidOperationException NullScopeException =
        new("Test service scope has not been initialized.");

    private IServiceScope? _scope;

    public Task InitializeAsync()
    {
        _scope = fixture.GetRequiredServiceProvider().CreateScope();
        return Task.CompletedTask;
    }

    public T GetRequiredService<T>() where T : notnull
    {
        return _scope is null
            ? throw NullScopeException
            : _scope.ServiceProvider.GetRequiredService<T>();
    }

    public async Task<TResponse> ExecuteAsync<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : IRequest<TResponse>
    {
        if (_scope is null)
        {
            throw NullScopeException;
        }

        var requestHandler = _scope
            .ServiceProvider
            .GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        var result = await requestHandler.HandleAsync(
            request,
            cancellationToken);

        return result;
    }

    public Task DisposeAsync()
    {
        _scope?.Dispose();
        return Task.CompletedTask;
    }
}