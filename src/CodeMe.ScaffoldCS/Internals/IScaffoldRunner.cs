namespace CodeMe.ScaffoldCS.Internals;

internal interface IScaffoldRunner
{
    Task RunAsync(CancellationToken cancellation = default);
}