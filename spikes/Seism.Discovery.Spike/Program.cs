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

    bool foundAny = false;

    foreach (string filePath in Directory.EnumerateFiles(projectPath))
    {
        string fileName = Path.GetFileName(filePath);
        string normalizedName = fileName.ToLowerInvariant();

        string? technology = normalizedName switch
        {
            var name when name.EndsWith(".csproj") => ".NET / C#",
            "package.json" => "JavaScript / TypeScript ecosystem",
            "pyproject.toml" or "requirements.txt" => "Python ecosystem",
            "pom.xml" or "build.gradle" or "build.gradle.kts" => "JVM ecosystem",
            _ => null
        };

        if (technology is null)
        {
            continue;
        }

        Console.WriteLine($"Знайдено ознаку: {technology}");
        Console.WriteLine($"Джерело: {fileName}");
        Console.WriteLine();

        foundAny = true;
    }

    if (!foundAny)
    {
        Console.WriteLine("Підтримуваних manifest-файлів у корені папки не знайдено.");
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