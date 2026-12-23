using Microsoft.Extensions.Options;

namespace CodeMe.ScaffoldCS.Metadata.Internals;

public class DefaultSourceFileAccessor : ISourceFileAccessor, IDisposable
{
    private readonly IDisposable? _optionsSubscription;

    private string? _basePath;

    public DefaultSourceFileAccessor(IOptionsMonitor<SourceFileAccessorOptions> options)
    {
        _basePath = PathHelper.ResolveBasePath(options.CurrentValue.BasePath);
        _optionsSubscription = options.OnChange(
            opt => { _basePath = PathHelper.ResolveBasePath(opt.BasePath); });
    }

    public void Dispose() => _optionsSubscription?.Dispose();

    public string ResolveFullPath(string path) => PathHelper.ResolveFullPath(_basePath, path);
}