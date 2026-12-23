using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace SOPQualityManagement.Services;

/// <summary>The editable content taken from an uploaded Word document.</summary>
public sealed record DocxContent(string Html, string? Title);

/// <summary>Thrown when a file cannot be opened as a Word document.</summary>
public sealed class InvalidDocumentException(string message, Exception inner) : Exception(message, inner);

/// <summary>
/// Checks uploaded files and converts Word documents with Syncfusion DocIO. The Rich Text Editor has no DOCX import,
/// so a DOCX is opened by DocIO and saved as HTML (images embedded as Base64), never read as plain text.
/// </summary>
public sealed partial class DocumentConversionService(ILogger<DocumentConversionService> logger)
{
    public const long MaxUploadBytes = 25L * 1024 * 1024;
    public const string WrongTypeMessage = "Only Word (.docx) files are supported.";
    public const string TooLargeMessage = "The file exceeds the 25 MB limit.";
    public const string InvalidDocumentMessage = "This file is not a valid Word document.";

    /// <summary>Returns the validation message for a picked file, or null when its type and size are accepted.</summary>
    public static string? ValidateFile(string fileName, long sizeInBytes)
    {
        if (!string.Equals(Path.GetExtension(fileName), ".docx", StringComparison.OrdinalIgnoreCase))
        {
            return WrongTypeMessage;
        }
        return sizeInBytes > MaxUploadBytes ? TooLargeMessage : null;
    }

    /// <summary>Converts a DOCX to HTML body content, keeping headings, paragraphs, emphasis, lists and tables.</summary>
    public DocxContent ConvertDocxToHtml(Stream docx)
    {
        WordDocument document;
        try
        {
            document = new WordDocument(docx, FormatType.Docx);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Upload is not a valid Word document.");
            throw new InvalidDocumentException(InvalidDocumentMessage, ex);
        }

        using (document)
        {
            // Inline CSS keeps the formatting on each element once the body is taken out of the HTML page.
            document.SaveOptions.HtmlExportCssStyleSheetType = CssStyleSheetType.Inline;
            document.SaveOptions.HtmlExportOmitXmlDeclaration = true;
            document.SaveOptions.HtmlExportHeadersFooters = false;

            using var html = new MemoryStream();
            document.Save(html, FormatType.Html);
            var page = Encoding.UTF8.GetString(html.ToArray());
            var title = document.BuiltinDocumentProperties?.Title;
            return new DocxContent(ExtractBody(page), string.IsNullOrWhiteSpace(title) ? null : title.Trim());
        }
    }

    /// <summary>Builds a PDF of a published SOP: a Word document from its HTML, rendered by DocIORenderer.</summary>
    public byte[] HtmlToPdf(string sopId, string title, string version, DateTime? effectiveDate, string contentHtml)
    {
        using var document = new WordDocument();
        var section = document.AddSection();
        var header = section.AddParagraph();
        header.AppendText($"{sopId}  ·  v{version}" + (effectiveDate is { } d ? $"  ·  Effective {d:yyyy-MM-dd}" : string.Empty));
        header.ApplyStyle(BuiltinStyle.Heading4);
        var heading = section.AddParagraph();
        heading.AppendText(title);
        heading.ApplyStyle(BuiltinStyle.Heading1);
        section.Body.InsertXHTML(contentHtml);

        using var renderer = new Syncfusion.DocIORenderer.DocIORenderer();
        using var pdf = renderer.ConvertToPDF(document);
        using var output = new MemoryStream();
        pdf.Save(output);
        return output.ToArray();
    }

    private static string ExtractBody(string page)
    {
        var match = BodyRegex().Match(page);
        return (match.Success ? match.Groups[1].Value : page).Trim();
    }

    [GeneratedRegex(@"<body[^>]*>(.*)</body>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex BodyRegex();
}
