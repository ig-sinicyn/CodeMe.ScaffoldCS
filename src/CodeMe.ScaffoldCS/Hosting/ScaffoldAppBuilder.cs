using CodeMe.ScaffoldCS.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CodeMe.ScaffoldCS.Hosting;

public class ScaffoldAppBuilder : IHostApplicationBuilder
{
    private readonly HostApplicationBuilder _builder;

    internal ScaffoldAppBuilder(HostApplicationBuilder builder)
    {
        _builder = builder;
        _builder.Services.AddScaffoldServices();
    }

    public void ConfigureContainer<TContainerBuilder>(
        IServiceProviderFactory<TContainerBuilder> factory,
        Action<TContainerBuilder>? configure = null) where TContainerBuilder : notnull =>
        _builder.ConfigureContainer(factory, configure);

    public IDictionary<object, object> Properties => ((IHostApplicationBuilder)_builder).Properties;

    public IConfigurationManager Configuration => _builder.Configuration;

    public IHostEnvironment Environment => _builder.Environment;

    public ILoggingBuilder Logging => _builder.Logging;

    public IMetricsBuilder Metrics => _builder.Metrics;

    public IServiceCollection Services => _builder.Services;

    public ScaffoldApp Build() => new(_builder.Build());
}