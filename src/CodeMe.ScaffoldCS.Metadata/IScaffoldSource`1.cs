namespace CodeMe.ScaffoldCS.Metadata;

public interface IScaffoldSource<out T> : IScaffoldSource
{
    public T Value { get; }
}