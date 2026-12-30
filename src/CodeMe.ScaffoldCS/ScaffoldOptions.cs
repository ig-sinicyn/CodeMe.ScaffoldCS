namespace CodeMe.ScaffoldCS;

public class ScaffoldOptions
{
    public string? OutputPath { get; set; }

    public string? InputModelPath { get; set; }

    public bool AllowOverwrite { get; set; }

    public ScaffoldRenderOptions Render { get; } = new();
}