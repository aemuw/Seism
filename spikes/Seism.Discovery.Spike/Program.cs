using System.Text.Json;
using Seism.Discovery.Spike;

if (args.Length < 1 ||
    args.Length > 2 ||
    args[0] == "--json" ||
    (args.Length == 2 && args[1] != "--json"))
{
    Console.Error.WriteLine(
        "Використання: Seism.Discovery.Spike <шлях> [--json]");

    return 1;
}

string projectPath = args[0];
bool jsonOutput = args.Length == 2;

if (!Directory.Exists(projectPath))
{
    Console.Error.WriteLine(
        $"Папка не існує або недоступна: {projectPath}");

    return 2;
}

try
{
    projectPath = Path.GetFullPath(projectPath);

    var scanner = new DiscoveryScanner();
    IReadOnlyList<TechnologyFinding> findings =
        await scanner.ScanAsync(projectPath);

    if (jsonOutput)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        string json = JsonSerializer.Serialize(findings, options);
        Console.WriteLine(json);

        return 0;
    }

    Console.WriteLine($"Аналіз папки: {projectPath}");
    Console.WriteLine();

    if (findings.Count == 0)
    {
        Console.WriteLine(
            "Підтримуваних manifest-файлів не знайдено.");
    }

    foreach (TechnologyFinding finding in findings)
    {
        Console.WriteLine($"Знайдено ознаку: {finding.Technology}");
        Console.WriteLine($"Джерело: {finding.EvidencePath}");
        Console.WriteLine();
    }

    return 0;
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"Помилка JSON: {exception.Message}");
    return 3;
}
catch (UnauthorizedAccessException)
{
    Console.Error.WriteLine("Немає дозволу на читання папки.");
    return 3;
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Помилка читання: {exception.Message}");
    return 3;
}
