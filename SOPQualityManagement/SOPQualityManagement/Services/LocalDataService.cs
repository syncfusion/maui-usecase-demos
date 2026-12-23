using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;

namespace SOPQualityManagement.Services;

/// <summary>
/// Loads the SOP data from JSON files in the app data folder and writes changes back.
/// On first run the seed files from Resources/Raw are copied there.
/// </summary>
public sealed class LocalDataService
{
    public const string SopsFile = "sops.json";
    public const string TemplatesFile = "sop-templates.json";
    public const string ReviewsFile = "review-history.json";
    public const string EventsFile = "audit-events.json";

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _folder;
    private readonly Func<string, Task<Stream>> _openSeed;
    private readonly ILogger<LocalDataService> _logger;

    public LocalDataService(string folder, Func<string, Task<Stream>> openSeed, ILogger<LocalDataService> logger)
    {
        _folder = folder;
        _openSeed = openSeed;
        _logger = logger;
    }

    public string UploadsFolder => Path.Combine(_folder, "uploads");

    /// <summary>Set when a data file could not be read and the seed copy was used instead.</summary>
    public string? LoadNotice { get; private set; }

    public async Task<SOPData> LoadAsync()
    {
        Directory.CreateDirectory(_folder);
        var failed = new List<string>();

        var seedSops = await ReadSeedAsync<SopsFile>(SopsFile);
        var sops = await ReadOrSeedAsync<SopsFile>(SopsFile, failed);
        if (sops.SchemaVersion < seedSops.SchemaVersion)
        {
            // A newer sample version ships a new dataset: start again from the seed.
            foreach (var file in new[] { SopsFile, ReviewsFile, EventsFile })
            {
                await CopySeedAsync(file);
            }
            sops = seedSops;
        }

        var data = new SOPData
        {
            SchemaVersion = sops.SchemaVersion,
            Sops = sops.Sops,
            // Templates and reference lists are read-only: always taken from the app package.
            Reference = await ReadSeedAsync<ReferenceData>(TemplatesFile),
            Reviews = await ReadOrSeedAsync<List<ReviewCommentModel>>(ReviewsFile, failed),
            Events = await ReadOrSeedAsync<List<AuditEventModel>>(EventsFile, failed)
        };

        LoadNotice = failed.Count == 0
            ? null
            : $"Some saved data could not be read ({string.Join(", ", failed)}). The sample data was restored.";
        return data;
    }

    /// <summary>Writes the changeable files. Each file goes to a temporary file first and then replaces the original.</summary>
    public async Task SaveAsync(SOPData data)
    {
        Directory.CreateDirectory(_folder);
        await WriteAtomicAsync(SopsFile, new SopsFile { SchemaVersion = data.SchemaVersion, Sops = data.Sops });
        await WriteAtomicAsync(ReviewsFile, data.Reviews);
        await WriteAtomicAsync(EventsFile, data.Events);
    }

    /// <summary>Keeps a copy of an uploaded original document and returns its path.</summary>
    public async Task<string> SaveUploadAsync(string sopId, byte[] content)
    {
        Directory.CreateDirectory(UploadsFolder);
        var path = Path.Combine(UploadsFolder, $"{sopId}.docx");
        await File.WriteAllBytesAsync(path, content);
        return path;
    }

    private async Task<T> ReadOrSeedAsync<T>(string file, List<string> failed) where T : new()
    {
        var path = Path.Combine(_folder, file);
        if (!File.Exists(path))
        {
            await CopySeedAsync(file);
        }

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions) ?? throw new JsonException($"{file} is empty.");
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            _logger.LogError(ex, "Could not read {File}; restoring the seed copy.", file);
            failed.Add(file);
            await CopySeedAsync(file);
            return await ReadSeedAsync<T>(file);
        }
    }

    private async Task<T> ReadSeedAsync<T>(string file) where T : new()
    {
        await using var stream = await _openSeed(file);
        return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions) ?? new T();
    }

    private async Task CopySeedAsync(string file)
    {
        await using var seed = await _openSeed(file);
        var temp = Path.Combine(_folder, file + ".tmp");
        await using (var target = File.Create(temp))
        {
            await seed.CopyToAsync(target);
        }
        File.Move(temp, Path.Combine(_folder, file), overwrite: true);
    }

    private async Task WriteAtomicAsync<T>(string file, T value)
    {
        var temp = Path.Combine(_folder, file + ".tmp");
        await using (var stream = File.Create(temp))
        {
            await JsonSerializer.SerializeAsync(stream, value, JsonOptions);
        }
        File.Move(temp, Path.Combine(_folder, file), overwrite: true);
    }
}
