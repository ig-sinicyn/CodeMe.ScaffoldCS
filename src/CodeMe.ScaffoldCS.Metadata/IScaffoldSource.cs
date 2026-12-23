namespace CodeMe.ScaffoldCS.Metadata;

public interface IScaffoldSource
{
    public ValueTask LoadAsync(CancellationToken cancellation = default);
}