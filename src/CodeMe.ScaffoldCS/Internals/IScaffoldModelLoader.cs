namespace CodeMe.ScaffoldCS.Internals;

internal interface IScaffoldModelLoader
{
    Task LoadAsync(CancellationToken cancellation = default);
}