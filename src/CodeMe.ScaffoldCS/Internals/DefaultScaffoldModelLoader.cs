using CodeMe.ScaffoldCS.Internals;
using CodeMe.ScaffoldCS.Metadata;
using Microsoft.Extensions.Logging;

namespace CodeMe.ScaffoldCS.V2;

internal sealed partial class DefaultScaffoldModelLoader(
    IEnumerable<IScaffoldSource> sources,
    ILogger<DefaultScaffoldModelLoader> logger) : IScaffoldModelLoader
{
    public async Task LoadAsync(CancellationToken cancellation = default)
    {
        var sourcesToLoad = sources.ToList();
        if (sourcesToLoad.Count == 0)
        {
            LogNoModelsToLoad();
            return;
        }

        LogModelLoadStart(sourcesToLoad.Count);

        foreach (var modelSource in sourcesToLoad)
        {
            try
            {
                await modelSource.LoadAsync(cancellation);
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                LogModelLoadFailed(ex, modelSource.GetType().Name, ex.Message);
                throw;
            }
        }

        LogModelLoadComplete(sourcesToLoad.Count);
    }

    [LoggerMessage(
        LogLevel.Information,
        "No model sources registered")]
    private partial void LogNoModelsToLoad();

    [LoggerMessage(
        LogLevel.Information,
        "Begin load {SourceCount} model source(s)")]
    private partial void LogModelLoadStart(int sourceCount);

    [LoggerMessage(
        LogLevel.Error,
        "Cannot load {SourceName} model source: {Message}")]
    private partial void LogModelLoadFailed(Exception ex, string sourceName, string message);

    [LoggerMessage(
        LogLevel.Information,
        "Successfully loaded all {SourceCount} model source(s)")]
    private partial void LogModelLoadComplete(int sourceCount);
}