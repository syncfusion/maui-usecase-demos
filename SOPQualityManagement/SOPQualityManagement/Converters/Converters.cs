using System.Globalization;
using SOPQualityManagement.Controls;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.Converters;

internal static class Palette
{
    public static Color Get(string key) =>
        Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color color ? color : Colors.Gray;
}

/// <summary>Status to chip color. ConverterParameter "Text" gives the text color; anything else the background.</summary>
public sealed class StatusToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is SOPStatus status ? Palette.Get($"Status{status}{(parameter as string == "Text" ? "Text" : "Back")}") : Colors.Transparent;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>Section change to badge color. ConverterParameter "Text" gives the text color; "Panel" a light panel fill.</summary>
public sealed class ChangeToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not SectionChange change)
        {
            return Colors.Transparent;
        }
        var part = parameter as string;
        if (part == "Panel" && change == SectionChange.Unchanged)
        {
            return Colors.Transparent;
        }
        return Palette.Get($"Change{change}{(part == "Text" ? "Text" : "Back")}");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>Audit event type to its timeline color.</summary>
public sealed class EventTypeToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not AuditEventType type)
        {
            return Colors.Gray;
        }
        var color = Palette.Get($"Event{type}");
        return parameter as string == "Back" ? color.WithAlpha(0.12f) : color;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>Audit event type to its timeline icon.</summary>
public sealed class EventTypeToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        AuditEventType.SopUploaded => Icons.UploadFile,
        AuditEventType.DocumentEdited => Icons.Edit,
        AuditEventType.RevisionCreated => Icons.Difference,
        AuditEventType.ReviewerAssigned => Icons.PersonAdd,
        AuditEventType.ReviewCommentAdded => Icons.Comment,
        AuditEventType.ChangesRequested => Icons.RateReview,
        AuditEventType.ReviewApproved => Icons.TaskAlt,
        AuditEventType.SignatureCaptured => Icons.Draw,
        AuditEventType.DocumentPublished => Icons.Publish,
        _ => Icons.Info
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>A template's SOP type to its gallery icon.</summary>
public sealed class SopTypeToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        "Healthcare" => Icons.MedicalServices,
        "Laboratory" => Icons.Science,
        "Manufacturing" => Icons.Factory,
        _ => Icons.Description
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value is not true;
}

/// <summary>True when the integer value is zero (used for empty-list messages).</summary>
public sealed class IsZeroConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value is 0;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>True when the value is a non-empty string or a non-null object.</summary>
public sealed class HasValueConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string s ? !string.IsNullOrWhiteSpace(s) : value is not null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
