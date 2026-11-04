using System.Text.Json;

namespace Seism.Discovery.Spike;

public sealed class PackageJsonAnalyzer
{
    private const int MaxManifestBytes = 1024 * 1024;

    public async Task<IReadOnlyList<string>> AnalyzeAsync(
        string manifestPath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await using var stream = new FileStream(
            manifestPath,
            new FileStreamOptions
            {
                Mode = FileMode.Open,
                Access = FileAccess.Read,
                Share = FileShare.Read,
                Options = FileOptions.Asynchronous
                    | FileOptions.SequentialScan
            });

        byte[] buffer = new byte[MaxManifestBytes + 1];
        int totalBytesRead = 0;

        while (totalBytesRead < buffer.Length)
        {
            int bytesRead = await stream.ReadAsync(
                buffer.AsMemory(totalBytesRead),
                cancellationToken);

            if (bytesRead == 0)
            {
                break;
            }

            totalBytesRead += bytesRead;

            if (totalBytesRead > MaxManifestBytes)
            {
                throw new IOException(
                    $"Manifest перевищує ліміт {MaxManifestBytes} байтів.");
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        using var jsonStream = new MemoryStream(
            buffer,
            index: 0,
            count: totalBytesRead,
            writable: false);

        using JsonDocument document = await JsonDocument.ParseAsync(
            jsonStream,
            cancellationToken: cancellationToken);

                JsonElement root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException(
                "Корінь package.json повинен бути JSON-об’єктом.");
        }

        var technologies = new List<string>();

        if (!root.TryGetProperty(
                "dependencies", out JsonElement dependencies))
        {
            return technologies;
        }

        if (dependencies.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException(
                "Секція dependencies повинна бути JSON-об’єктом.");
        }

        if (dependencies.TryGetProperty(
                "express", out JsonElement express))
        {
            if (express.ValueKind != JsonValueKind.String)
            {
                throw new JsonException(
                    "Значення залежності express повинно бути рядком.");
            }

            technologies.Add("Express");
        }

        return technologies;
    }
}