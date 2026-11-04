namespace Seism.Discovery.Spike;

public sealed class DiscoveryScanner
{
    public IReadOnlyList<TechnologyFinding> Scan(string projectPath)
    {
        var findings = new List<TechnologyFinding>();
        
        foreach (string filePath in Directory.EnumerateFiles(projectPath))
        {
            string fileName = Path.GetFileName(filePath);
            string normalizedName = fileName.ToLowerInvariant();

            string? technology = normalizedName switch
            {
                var name when name.EndsWith(".csproj") => ".NET / C#",
                "package.json" => "JavaScript / TypeScript ecosystem",
                "pyproject.toml" or "requirements.txt" => "Python ecosystem",
                "pom.xml" or "build.gradle" or "build.gradle.kts"
                    => "JVM ecosystem",
                _ => null
            };
            
            if (technology is null)
            {
                continue;
            }

            string evidencePath = Path.GetRelativePath(projectPath, filePath);

            findings.Add(new TechnologyFinding(technology, evidencePath));
        }

        return findings;
    }
}