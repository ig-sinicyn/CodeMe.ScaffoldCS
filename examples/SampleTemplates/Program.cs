using CodeMe.ScaffoldCS;
using CodeMe.ScaffoldCS.DependencyInjection;
using CodeMe.ScaffoldCS.Hosting;
using CodeMe.ScaffoldCS.Metadata.DependencyInjection;

namespace SampleTemplates;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = ScaffoldApp.Create(args);

        var options = new ScaffoldOptions();

        builder.Services.AddModelSources()
            .AddCSharpSource(options.ModelPath!);

        builder.Services.AddScaffold()
            .AddScaffoldPart<CreateRequestFile>()
            .AddScaffoldPart<UpdateRequestFile>();

        await builder.Build().RunAsync();
    }
}