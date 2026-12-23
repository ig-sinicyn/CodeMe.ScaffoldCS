using CodeMe.ScaffoldCS.Metadata.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace CodeMe.ScaffoldCS.Metadata.UnitTests.Infrastructure;

public sealed class CSharpMetadataFixture : IAsyncLifetime
{
    private readonly IServiceProvider _services;

    public CSharpMetadataFixture()
    {
        var services = new ServiceCollection();
        services
            .AddScaffoldSources()
            .AddCSharpSource(WellKnownTestClasses.BasicDtos);

        _services = services.BuildServiceProvider();
        ModelProvider = _services.GetRequiredService<ICSharpSource>();
    }

    public ICSharpSource ModelProvider { get; }

    public async ValueTask InitializeAsync()
    {
        var sources = _services.GetServices<IScaffoldSource>();
        foreach (var modelSource in sources)
        {
            await modelSource.LoadAsync();
        }
    }

    public ValueTask DisposeAsync()
    {
        (_services as IDisposable)?.Dispose();
        return ValueTask.CompletedTask;
    }
}