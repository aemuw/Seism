using Seism.Discovery.Spike;
using Xunit;

namespace Seism.Discovery.Spike.Tests;

public sealed class DiscoveryScannerTests : IDisposable
{
    private readonly DirectoryInfo _root =
        Directory.CreateTempSubdirectory("Seism.Discovery.Tests.");

    [Fact]
    public void Scan_FindsNestedManifestsAndSkipsExcludedDirectories()
    {
        CreateFile(Path.Combine("backend", "Demo.csproj"));
        CreateFile(Path.Combine("frontend", "package.json"));

        CreateFile(Path.Combine("backend", "bin", "Generated.csproj"));
        CreateFile(Path.Combine(
            "frontend", "node_modules", "demo", "package.json"));

        var scanner = new DiscoveryScanner();

        IReadOnlyList<TechnologyFinding> findings =
            scanner.Scan(_root.FullName);

        Assert.Collection(
            findings,
            finding =>
            {
                Assert.Equal(".NET / C#", finding.Technology);
                Assert.Equal(
                    Path.Combine("backend", "Demo.csproj"),
                    finding.EvidencePath);
            },
            finding =>
            {
                Assert.Equal(
                    "JavaScript / TypeScript ecosystem",
                    finding.Technology);
                Assert.Equal(
                    Path.Combine("frontend", "package.json"),
                    finding.EvidencePath);
            });
    }

    [Fact]
    public void Scan_WhenEntryLimitIsExceeded_Throws()
    {
        CreateFile("first.txt");
        CreateFile("second.txt");

        var scanner = new DiscoveryScanner();
        var options = new ScanOptions { MaxEntries = 1 };

        Assert.Throws<IOException>(
            () => scanner.Scan(_root.FullName, options));
    }

    [Fact]
    public void Scan_WithDepthLimitOfZero_RejectsChildDirectory()
    {
        CreateFile(Path.Combine("backend", "Demo.csproj"));

        var scanner = new DiscoveryScanner();
        var options = new ScanOptions { MaxDepth = 0 };

        Assert.Throws<IOException>(
            () => scanner.Scan(_root.FullName, options));
    }

    [Fact]
    public void Scan_WithDepthLimitOfOne_AllowsDirectChildManifest()
    {
        CreateFile(Path.Combine("backend", "Demo.csproj"));

        var scanner = new DiscoveryScanner();
        var options = new ScanOptions { MaxDepth = 1 };

        IReadOnlyList<TechnologyFinding> findings =
            scanner.Scan(_root.FullName, options);

        TechnologyFinding finding = Assert.Single(findings);

        Assert.Equal(
            Path.Combine("backend", "Demo.csproj"),
            finding.EvidencePath);
    }

    [Fact]
    public void Scan_WithCanceledToken_Throws()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var scanner = new DiscoveryScanner();

        Assert.Throws<OperationCanceledException>(
            () => scanner.Scan(
                _root.FullName,
                cancellationToken: cancellation.Token));
    }

    private void CreateFile(string relativePath)
    {
        string fullPath = Path.Combine(_root.FullName, relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, string.Empty);
    }

    public void Dispose()
    {
        if (_root.Exists)
        {
            _root.Delete(recursive: true);
        }
    }
}