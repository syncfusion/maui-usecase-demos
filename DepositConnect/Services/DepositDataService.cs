using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using DepositConnect.Models;

namespace DepositConnect.Services;

public sealed record DepositData(
    IReadOnlyList<ExistingDeposit> Deposits,
    IReadOnlyList<DepositProduct> Products,
    IReadOnlyList<DepositActivity> Activities,
    AccountsData Accounts);

public sealed record LoadResult<T>(T? Value, bool Succeeded);

public interface IDepositDataService
{
    Task<LoadResult<DepositData>> LoadAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Reads the synthetic seed JSON embedded in the app and simulates a short network load.
/// </summary>
public sealed class DepositDataService(TimeProvider timeProvider, ILogger<DepositDataService> logger) : IDepositDataService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<LoadResult<DepositData>> LoadAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(600), timeProvider, cancellationToken);

        try
        {
            var deposits = Read<List<ExistingDeposit>>("Deposits.json");
            var products = Read<List<DepositProduct>>("Products.json");
            var activities = Read<List<DepositActivity>>("Activities.json");
            var accounts = Read<AccountsData>("Accounts.json");
            return new LoadResult<DepositData>(new DepositData(deposits, products, activities, accounts), true);
        }
        catch (Exception ex) when (ex is JsonException or IOException or InvalidOperationException)
        {
            logger.LogError(ex, "Deposit Connect seed data could not be loaded.");
            return new LoadResult<DepositData>(null, false);
        }
    }

    private static T Read<T>(string resourceName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith(resourceName, StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Missing resource {resourceName}.");
        return JsonSerializer.Deserialize<T>(stream, Options)
            ?? throw new JsonException($"Empty resource {resourceName}.");
    }
}
