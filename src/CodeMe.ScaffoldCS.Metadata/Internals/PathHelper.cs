namespace CodeMe.ScaffoldCS.Metadata.Internals;

public static class PathHelper
{
    public static readonly StringComparer PathComparer = StringComparer.OrdinalIgnoreCase;

    public static string? ResolveBasePath(string? basePath) => basePath == null
        ? null
        : Path.GetFullPath(basePath);

    public static string ResolveFullPath(string? basePath, string relativePath) =>
        basePath == null
            ? Path.GetFullPath(relativePath)
            : Path.Combine(basePath, relativePath);
}