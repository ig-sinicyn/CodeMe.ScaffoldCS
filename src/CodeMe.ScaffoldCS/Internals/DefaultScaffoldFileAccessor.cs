using CodeMe.ScaffoldCS.Metadata.Internals;
using Microsoft.Extensions.Options;

namespace CodeMe.ScaffoldCS.Internals;

public class DefaultScaffoldFileAccessor : IScaffoldFileAccessor, IDisposable
{
    private readonly IDisposable? _optionsSubscription;

    private string? _basePath;

    public DefaultScaffoldFileAccessor(IOptionsMonitor<ScaffoldOptions> options)
    {
        _basePath = PathHelper.ResolveBasePath(options.CurrentValue.OutputPath);
        _optionsSubscription = options.OnChange(
            opt =>
            {
                _basePath = PathHelper.ResolveBasePath(opt.OutputPath);
            });
    }

    public void Dispose() => _optionsSubscription?.Dispose();

    public string ResolveFullPath(string path) => PathHelper.ResolveFullPath(_basePath, path);
}