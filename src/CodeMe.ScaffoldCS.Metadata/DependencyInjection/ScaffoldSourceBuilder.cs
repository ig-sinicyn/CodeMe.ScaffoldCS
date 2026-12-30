using Microsoft.Extensions.DependencyInjection;

namespace CodeMe.ScaffoldCS.Metadata.DependencyInjection;

public class ScaffoldSourceBuilder(IServiceCollection services)
{
    public IServiceCollection Services => services;

    public IServiceCollection Build() => services;
}