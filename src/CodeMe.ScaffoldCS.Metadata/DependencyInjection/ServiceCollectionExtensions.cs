using System.Reflection;
using CodeMe.ScaffoldCS.Metadata.CSharp;
using CodeMe.ScaffoldCS.Metadata.Internals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CodeMe.ScaffoldCS.Metadata.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static ScaffoldSourceBuilder AddScaffoldSources(this IServiceCollection services)
    {
        services.AddSourceServices();

        return new ScaffoldSourceBuilder(services);
    }

    private static IServiceCollection AddSourceServices(this IServiceCollection services)
    {
        services.AddOptions<SourceFileAccessorOptions>();
        services.TryAddSingleton<ISourceFileAccessor, DefaultSourceFileAccessor>();

        return services;
    }

    public static ScaffoldSourceBuilder SetBasePath(this ScaffoldSourceBuilder sourceBuilder, string? path)
    {
        sourceBuilder.Services.AddOptions<SourceFileAccessorOptions>().Configure(opt => opt.BasePath = path);
        return sourceBuilder;
    }

    public static ScaffoldSourceBuilder AddCSharpSource(this ScaffoldSourceBuilder sourceBuilder, string filename)
    {
        ArgumentException.ThrowIfNullOrEmpty(filename);

        sourceBuilder.Services.AddCSharpSourceProvider(opt => opt.SourceFileNames.Add(filename));
        return sourceBuilder;
    }

    public static ScaffoldSourceBuilder AddCSharpSource(
        this ScaffoldSourceBuilder sourceBuilder,
        string filename,
        string content)
    {
        ArgumentException.ThrowIfNullOrEmpty(filename);
        ArgumentException.ThrowIfNullOrEmpty(content);

        sourceBuilder.Services.AddCSharpSourceProvider(opt => opt.SourceFiles.Add(filename, content));
        return sourceBuilder;
    }

    public static ScaffoldSourceBuilder AddCSharpSources(
        this ScaffoldSourceBuilder sourceBuilder,
        IReadOnlyDictionary<string, string> sourceFiles)
    {
        ArgumentNullException.ThrowIfNull(sourceFiles);

        sourceBuilder.Services.AddCSharpSourceProvider(
            opt =>
            {
                foreach (var (fileName, content) in sourceFiles)
                {
                    opt.SourceFiles.Add(fileName, content);
                }
            });
        return sourceBuilder;
    }

    public static ScaffoldSourceBuilder AddCSharpReference(this ScaffoldSourceBuilder sourceBuilder, Type assemblyType) =>
        sourceBuilder.AddCSharpReference(assemblyType.Assembly.Location);

    public static ScaffoldSourceBuilder AddCSharpReference(this ScaffoldSourceBuilder sourceBuilder, Assembly assembly) =>
        sourceBuilder.AddCSharpReference(assembly.Location);

    public static ScaffoldSourceBuilder AddCSharpReference(
        this ScaffoldSourceBuilder sourceBuilder,
        string assemblyPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(assemblyPath);

        sourceBuilder.Services.ConfigureCSharpSourceProvider(opt => opt.SourceReferences.Add(assemblyPath));
        return sourceBuilder;
    }

    private static IServiceCollection AddCSharpSourceProvider(
        this IServiceCollection services,
        Action<CSharpSourceProviderOptions>? configure = null)
    {
        var optionsBuilder = services.AddOptions<CSharpSourceProviderOptions>();
        services.AddScaffoldSource<ICSharpSource, CSharpSource>();

        if (configure != null)
        {
            optionsBuilder.Configure(configure);
        }

        return services;
    }

    private static IServiceCollection ConfigureCSharpSourceProvider(
        this IServiceCollection services,
        Action<CSharpSourceProviderOptions> configure)
    {
        services.AddOptions<CSharpSourceProviderOptions>().Configure(configure);

        return services;
    }

    public static ScaffoldSourceBuilder AddScaffoldSource<TInterface, TImplementation>(
        this ScaffoldSourceBuilder sourceBuilder)
        where TInterface : class
        where TImplementation : class, TInterface, IScaffoldSource
    {
        sourceBuilder.Services.AddScaffoldSource<TInterface, TImplementation>();
        return sourceBuilder;
    }

    private static IServiceCollection AddScaffoldSource<TInterface, TImplementation>(this IServiceCollection services)
        where TInterface : class
        where TImplementation : class, TInterface, IScaffoldSource
    {
        var oldCount = services.Count;
        services.TryAddSingleton<TInterface, TImplementation>();
        if (services.Count > oldCount)
        {
            services.AddSingleton<IScaffoldSource>(
                provider => (IScaffoldSource)provider.GetRequiredService<TInterface>());
        }

        return services;
    }
}