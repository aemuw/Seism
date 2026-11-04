using System.Text.Json;

namespace Seism.Discovery.Spike;

public sealed class DiscoveryScanner
{
    private static readonly HashSet<string> ExcludedDirectories =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".git",
            "bin",
            "obj",
            "node_modules",
            ".venv",
            "dist",
            "work"
        };

    public IReadOnlyList<TechnologyFinding> Scan(
        string projectPath,
        ScanOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new ScanOptions();

        ArgumentOutOfRangeException.ThrowIfNegative(options.MaxDepth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.MaxEntries);

        string rootPath = Path.GetFullPath(projectPath);

        if (!Directory.Exists(rootPath))
        {
            throw new DirectoryNotFoundException(
                $"Папка не існує або недоступна: {rootPath}");
        }

        if ((File.GetAttributes(rootPath) & FileAttributes.ReparsePoint) != 0)
        {
            throw new IOException(
                "Коренева папка не повинна бути символічним посиланням.");
        }

        var findings = new List<TechnologyFinding>();
        int visitedEntries = 0;

        VisitDirectory(rootPath, depth: 0);

        return findings
            .OrderBy(
                finding => finding.EvidencePath,
                StringComparer.OrdinalIgnoreCase)
            .ToArray();

        void VisitDirectory(string directoryPath, int depth)
        {
            cancellationToken.ThrowIfCancellationRequested();

            foreach (string entryPath in
                     Directory.EnumerateFileSystemEntries(directoryPath))
            {
                cancellationToken.ThrowIfCancellationRequested();

                visitedEntries++;

                if (visitedEntries > options.MaxEntries)
                {
                    throw new IOException(
                        $"Перевищено ліміт елементів: {options.MaxEntries}.");
                }

                FileAttributes attributes = File.GetAttributes(entryPath);

                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }

                string entryName = Path.GetFileName(entryPath);

                if ((attributes & FileAttributes.Directory) != 0)
                {
                    if (ExcludedDirectories.Contains(entryName))
                    {
                        continue;
                    }

                    if (depth >= options.MaxDepth)
                    {
                        throw new IOException(
                            $"Перевищено глибину обходу: {options.MaxDepth}.");
                    }

                    VisitDirectory(entryPath, depth + 1);
                    continue;
                }

                string? technology = DetectTechnology(entryName);

                if (technology is null)
                {
                    continue;
                }

                string evidencePath =
                    Path.GetRelativePath(rootPath, entryPath);

                findings.Add(
                    new TechnologyFinding(technology, evidencePath));
            }
        }
    }

    public async Task<IReadOnlyList<TechnologyFinding>> ScanAsync(
        string projectPath,
        ScanOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        string rootPath = Path.GetFullPath(projectPath);

        IReadOnlyList<TechnologyFinding> manifestFindings =
            Scan(rootPath, options, cancellationToken);

        var findings = manifestFindings.ToList();
        var analyzer = new PackageJsonAnalyzer();

        foreach (TechnologyFinding finding in manifestFindings)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string fileName = Path.GetFileName(finding.EvidencePath);

            if (!string.Equals(
                    fileName,
                    "package.json",
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string manifestPath =
                Path.Combine(rootPath, finding.EvidencePath);

            IReadOnlyList<string> technologies;

            try
            {
                technologies = await analyzer.AnalyzeAsync(
                    manifestPath,
                    cancellationToken);
            }
            catch (JsonException exception)
            {
                throw new JsonException(
                    $"Некоректний manifest '{finding.EvidencePath}': "
                    + exception.Message,
                    exception);
            }

            foreach (string technology in technologies)
            {
                findings.Add(new TechnologyFinding(
                    technology,
                    finding.EvidencePath));
            }
        }

        return findings
            .OrderBy(
                finding => finding.EvidencePath,
                StringComparer.OrdinalIgnoreCase)
            .ThenBy(
                finding => finding.Technology,
                StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string? DetectTechnology(string fileName)
    {
        return fileName.ToLowerInvariant() switch
        {
            var name when name.EndsWith(".csproj") => ".NET / C#",
            "package.json" => "JavaScript / TypeScript ecosystem",
            "pyproject.toml" or "requirements.txt" => "Python ecosystem",
            "pom.xml" or "build.gradle" or "build.gradle.kts"
                => "JVM ecosystem",
            _ => null
        };
    }
}