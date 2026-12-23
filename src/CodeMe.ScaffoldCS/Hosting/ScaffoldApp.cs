using CodeMe.ScaffoldCS.Internals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CodeMe.ScaffoldCS.Hosting;

public class ScaffoldApp : IHost
{
    public static ScaffoldAppBuilder Create() =>
        Create(new HostApplicationBuilderSettings());

    public static ScaffoldAppBuilder Create(string[] args) =>
        Create(
            new HostApplicationBuilderSettings
            {
                Args = args
            });

    public static ScaffoldAppBuilder Create(HostApplicationBuilderSettings settings) =>
        new(Host.CreateApplicationBuilder(settings));

    private readonly IHost _host;

    internal ScaffoldApp(IHost host)
    {
        _host = host;
    }

    public IServiceProvider Services => _host.Services;

    public void Dispose() => _host.Dispose();

    public Task StartAsync(CancellationToken cancellationToken = new()) =>
        _host.StartAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken = new()) =>
        _host.StopAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellation = default)
    {
        var loader = Services.GetRequiredService<IScaffoldModelLoader>();
        var runner = Services.GetRequiredService<IScaffoldRunner>();

        await loader.LoadAsync(cancellation);
        await runner.RunAsync(cancellation);
    }
}