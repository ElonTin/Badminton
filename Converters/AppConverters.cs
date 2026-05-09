using System.Globalization;

namespace BadmintonApp.Converters;

/// <summary>True → ❤️, False → 🤍</summary>
public class BoolToFavIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "❤️" : "🤍";
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Selected slot → PrimaryColor border, else DividerColor</summary>
public class BoolToSlotBorderConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? Color.FromArgb("#C8FF00")
            : Color.FromArgb("#2A2A2A");
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Selected slot → PrimaryColor bg, else SurfaceColor</summary>
public class BoolToSlotBgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? Color.FromArgb("#C8FF00")
            : Color.FromArgb("#1A1A1A");
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Selected → dark text, else white</summary>
public class BoolToSlotTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? Color.FromArgb("#0D0D0D")
            : Color.FromArgb("#FFFFFF");
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Available → white, unavailable → muted</summary>
public class AvailableToTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? Color.FromArgb("#FFFFFF")
            : Color.FromArgb("#444444");
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>BookingStatus → display color</summary>
public class StatusToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Models.BookingStatus status)
        {
            return status switch
            {
                Models.BookingStatus.Upcoming => Color.FromArgb("#C8FF00"),
                Models.BookingStatus.Completed => Color.FromArgb("#34C759"),
                Models.BookingStatus.Cancelled => Color.FromArgb("#FF3B30"),
                _ => Color.FromArgb("#888888")
            };
        }
        return Color.FromArgb("#888888");
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>BookingStatus → display string</summary>
public class StatusToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Models.BookingStatus status)
        {
            return status switch
            {
                Models.BookingStatus.Upcoming => "UPCOMING",
                Models.BookingStatus.Completed => "COMPLETED",
                Models.BookingStatus.Cancelled => "CANCELLED",
                _ => "UNKNOWN"
            };
        }
        return "";
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Radio selected → filled circle color</summary>
public class BoolToRadioColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Color.FromArgb("#C8FF00") : Color.FromArgb("#2A2A2A");
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
