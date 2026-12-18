using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace DepositConnect.Services;

public interface IStatementExportService
{
    /// <summary>Writes the rows to a CSV file in the cache folder and opens the platform share sheet with it.</summary>
    Task ShareStatementAsync(string fileName, string title, IReadOnlyList<string[]> rows);
}

/// <summary>
/// Exports an account statement as CSV. CSV opens in any spreadsheet app and needs no PDF library;
/// the header row is Date, Description, Amount, Status.
/// </summary>
public sealed partial class StatementExportService : IStatementExportService
{
    private static readonly string[] Header = ["Date", "Description", "Amount", "Status"];

    public async Task ShareStatementAsync(string fileName, string title, IReadOnlyList<string[]> rows)
    {
        var path = Path.Combine(FileSystem.CacheDirectory, fileName);
        await File.WriteAllTextAsync(path, BuildCsv(rows), Encoding.UTF8);
        await Share.Default.RequestAsync(new ShareFileRequest(title, new ShareFile(path)));
    }

    private static string BuildCsv(IEnumerable<string[]> rows)
    {
        var builder = new StringBuilder();
        AppendLine(builder, Header);
        foreach (var row in rows)
        {
            AppendLine(builder, row);
        }

        return builder.ToString();
    }

    private static void AppendLine(StringBuilder builder, IEnumerable<string> fields)
    {
        builder.AppendJoin(',', fields.Select(Escape));
        builder.Append("\r\n");
    }

    // Signed currency amounts such as +$1,200.00 or -$50.00 are plain numbers, so they stay unprefixed.
    [GeneratedRegex(@"^[+-]\$?[\d,]+(\.\d+)?$")]
    private static partial Regex SignedAmount();

    /// <summary>
    /// Prefixes fields that a spreadsheet would run as a formula (starting with =, +, - or @) with a single quote,
    /// then quotes a field that contains a comma, quote or line break, doubling any quotes inside it.
    /// </summary>
    private static string Escape(string field)
    {
        if (field.Length > 0 && field[0] is '=' or '+' or '-' or '@' && !SignedAmount().IsMatch(field))
        {
            field = "'" + field;
        }

        return field.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{field.Replace("\"", "\"\"")}\"" : field;
    }
}
