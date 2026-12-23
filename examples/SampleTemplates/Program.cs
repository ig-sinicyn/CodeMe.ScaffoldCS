using CodeMe.Basics.CommandLine;
using CodeMe.ScaffoldCS.DependencyInjection;
using CodeMe.ScaffoldCS.Hosting;
using CodeMe.ScaffoldCS.Metadata.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace SampleTemplates;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var rootCommand = new CommandBuilder()
            .MapRoot(typeof(Program), nameof(RenderRequests))
            .Build();
        await rootCommand
            .Parse(args)
            .InvokeAsync();
    }

    public static async Task RenderRequests(RenderArgs args)
    {
        var app = ScaffoldApp.Create();

        app.Services.AddScaffoldSources()
            .AddCSharpSource(args.InputFile);

        app.Services
            .AddSingleton(new RequestRenderOptions(args.InputFile))
            .AddScaffold(
                opt =>
                {
                    opt.OutputPath = args.OutputDirectory;
                    opt.AllowOverwrite = args.AllowOverwrite;
                })
            .AddScaffoldPart<CreateRequestFile>()
            .AddScaffoldPart<UpdateRequestFile>();

        await app.Build().RunAsync();
    }

    public record RenderArgs(
        [CommandArgument] string InputFile,
        [CommandArgument] string? OutputDirectory,
        [CommandOption] bool AllowOverwrite = false);
}