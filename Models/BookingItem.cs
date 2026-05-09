namespace BadmintonApp.Models;

public class BookingItem
{
    public int Id { get; set; }
    public int CourtId { get; set; }
    public string CourtName { get; set; } = string.Empty;
    public string CourtLabel { get; set; } = string.Empty;   // e.g. "Court 01"
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Price { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Upcoming;

    public string DateDisplay => Date.ToString("MMM dd, yyyy");
    public string TimeDisplay => $"{StartTime} - {EndTime} ({DurationHours} hr{(DurationHours > 1 ? "s" : "")})";
    public string PriceDisplay => $"${Price:0.00}";
}

public enum BookingStatus
{
    Upcoming,
    Completed,
    Cancelled
}
