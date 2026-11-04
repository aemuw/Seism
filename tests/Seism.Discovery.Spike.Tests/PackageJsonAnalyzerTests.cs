using System.Text.Json;
using Seism.Discovery.Spike;
using Xunit;

namespace Seism.Discovery.Spike.Tests;

public sealed class PackageJsonAnalyzerTests : IDisposable
{
    private readonly DirectoryInfo _root =
        Directory.CreateTempSubdirectory("Seism.PackageJson.Tests.");

    [Fact]
    public async Task AnalyzeAsync_WhenExpressIsDeclared_ReturnsExpress()
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");

        const string manifest = """
            {
              "name": "sample-api",
              "dependencies": {
                "express": "^5.0.0"
              }
            }
            """;

        await File.WriteAllTextAsync(manifestPath, manifest);

        var analyzer = new PackageJsonAnalyzer();

        IReadOnlyList<string> technologies =
            await analyzer.AnalyzeAsync(manifestPath);

        Assert.Equal("Express", Assert.Single(technologies));
    }

    [Theory]
    [InlineData("""{"dependencies":{"some-other-package":"1.0.0"}}""")]
    [InlineData("""{"devDependencies":{"express":"^5.0.0"}}""")]
    public async Task AnalyzeAsync_WhenExpressIsNotInDependencies_ReturnsEmpty(
        string manifest)
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");
        await File.WriteAllTextAsync(manifestPath, manifest);

        var analyzer = new PackageJsonAnalyzer();

        IReadOnlyList<string> technologies =
            await analyzer.AnalyzeAsync(manifestPath);

        Assert.Empty(technologies);
    }

    [Fact]
    public async Task AnalyzeAsync_WithCanceledToken_Throws()
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");
        await File.WriteAllTextAsync(manifestPath, "{}");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var analyzer = new PackageJsonAnalyzer();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => analyzer.AnalyzeAsync(
                manifestPath,
                cancellation.Token));
    }

    [Fact]
    public async Task AnalyzeAsync_WhenManifestExceedsOneMiB_Throws()
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");

        //коректний JSON, який перевищує ліміт навіть без урахування BOM
        string manifest = new string(' ', 1024 * 1024) + "{}";
        await File.WriteAllTextAsync(manifestPath, manifest);

        var analyzer = new PackageJsonAnalyzer();

        await Assert.ThrowsAsync<IOException>(
            () => analyzer.AnalyzeAsync(manifestPath));
    }

    [Fact]
    public async Task AnalyzeAsync_WhenManifestIsExactlyOneMiB_ReturnsEmpty()
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");

        byte[] content = new byte[1024 * 1024];
        Array.Fill(content, (byte)' ');

        content[^2] = (byte)'{';
        content[^1] = (byte)'}';

        await File.WriteAllBytesAsync(manifestPath, content);

        var analyzer = new PackageJsonAnalyzer();

        IReadOnlyList<string> technologies =
            await analyzer.AnalyzeAsync(manifestPath);

        Assert.Empty(technologies);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{"dependencies":null}""")]
    [InlineData("""{"dependencies":{"express":null}}""")]
    public async Task AnalyzeAsync_WhenManifestStructureIsInvalid_ThrowsJsonException(
        string manifest)
    {
        string manifestPath = Path.Combine(_root.FullName, "package.json");
        await File.WriteAllTextAsync(manifestPath, manifest);

        var analyzer = new PackageJsonAnalyzer();

        await Assert.ThrowsAsync<JsonException>(
            () => analyzer.AnalyzeAsync(manifestPath));
    }

    public void Dispose()
    {
        if (_root.Exists)
        {
            _root.Delete(recursive: true);
        }
    }
}