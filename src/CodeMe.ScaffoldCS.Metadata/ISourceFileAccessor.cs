namespace CodeMe.ScaffoldCS.Metadata;

public interface ISourceFileAccessor
{
    public string ResolveFullPath(string path);
}