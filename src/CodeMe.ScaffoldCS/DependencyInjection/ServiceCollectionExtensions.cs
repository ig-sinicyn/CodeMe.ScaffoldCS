using CodeMe.ScaffoldCS.Infrastructure.Options;
using CodeMe.ScaffoldCS.Internals;
using CodeMe.ScaffoldCS.Metadata.DependencyInjection;
using CodeMe.ScaffoldCS.Metadata.Internals;
using CodeMe.ScaffoldCS.V2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CodeMe.ScaffoldCS.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static ScaffoldBuilder AddScaffold(this IServiceCollection services)
    {
        services.AddScaffoldServices();

        return new ScaffoldBuilder(services);
    }

    public static ScaffoldBuilder AddScaffold(this IServiceCollection services, Action<ScaffoldOptions> configure) => 
        services.AddScaffold().ConfigureScaffold(configure);

    internal static IServiceCollection AddScaffoldServices(this IServiceCollection services)
    {
        services.AddOptions<ScaffoldOptions>();

        services.AddScaffoldSources();
        services.AddOptions<SourceFileAccessorOptions>().Bind(
            (SourceFileAccessorOptions opt, ScaffoldOptions dep) => opt.BasePath = dep.InputModelPath);

        services.TryAddSingleton<IScaffoldFileAccessor, DefaultScaffoldFileAccessor>();
        services.TryAddSingleton<IScaffoldModelLoader, DefaultScaffoldModelLoader>();
        services.TryAddSingleton<IScaffoldRunner, DefaultScaffoldRunner>();

        return services;
    }
    
    public static ScaffoldBuilder ConfigureScaffold(
        this ScaffoldBuilder builder,
        ScaffoldOptions options)
    {
        var optionsBuilder = builder.Services.AddOptions<ScaffoldOptions>();
        optionsBuilder.Configure(
            opt =>
            {
                opt.AllowOverwrite = options.AllowOverwrite;
                opt.InputModelPath = options.InputModelPath;
                opt.OutputPath = options.OutputPath;
                opt.Render.EncodingName = options.Render.EncodingName;
                opt.Render.CultureName = options.Render.CultureName;
                opt.Render.NewLineFormat = options.Render.NewLineFormat;
            });

        return builder;
    }

    public static ScaffoldBuilder ConfigureScaffold(
        this ScaffoldBuilder builder,
        Action<ScaffoldOptions> configure)
    {
        builder.Services.AddOptions<ScaffoldOptions>().Configure(configure);

        return builder;
    }

    public static ScaffoldBuilder AddScaffoldPart<TPart>(this ScaffoldBuilder builder) =>
        builder.AddScaffoldPart(typeof(TPart));

    public static ScaffoldBuilder AddScaffoldPart(
        this ScaffoldBuilder builder,
        Type scaffoldPart)
    {
        if (!scaffoldPart.IsAssignableTo(typeof(IScaffoldPart)))
        {
            throw new ArgumentException(
                $"The {scaffoldPart} type must implement {nameof(IScaffoldPart)} interface", nameof(scaffoldPart));
        }

        builder.Services.AddSingleton(typeof(IScaffoldPart), scaffoldPart);

        return builder;
    }
}