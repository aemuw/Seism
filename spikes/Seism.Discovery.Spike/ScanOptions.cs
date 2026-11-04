namespace Seism.Discovery.Spike;

public sealed record ScanOptions
{
    public int MaxDepth { get; init; } = 10;

    public int MaxEntries { get; init; } = 10000;
}