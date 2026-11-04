using Seism.Discovery.Spike;

if (args.Length != 1)
{
    Console.Error.WriteLine(
        "Вкажи один аргумент: шлях до папки проєкту.");

    return 1;
}

string projectPath = args[0];

if (!Directory.Exists(projectPath))
{
    Console.Error.WriteLine(
        $"Папка не існує або недоступна: {projectPath}");

    return 2;
}

try
{
    projectPath = Path.GetFullPath(projectPath);

    Console.WriteLine($"Аналіз папки: {projectPath}");
    Console.WriteLine();

    var scanner = new DiscoveryScanner();
    IReadOnlyList<TechnologyFinding> findings =
        scanner.Scan(projectPath);

    if (findings.Count == 0)
    {
        Console.WriteLine(
            "Підтримуваних manifest-файлів у корені папки не знайдено.");
    }

    foreach (TechnologyFinding finding in findings)
    {
        Console.WriteLine($"Знайдено ознаку: {finding.Technology}");
        Console.WriteLine($"Джерело: {finding.EvidencePath}");
        Console.WriteLine();
    }

    return 0;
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