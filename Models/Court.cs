namespace BadmintonApp.Models;

public class Court
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal PricePerHour { get; set; }
    public double Distance { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsLive { get; set; }
    public bool IsFeatured { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<TimeSlot> TimeSlots { get; set; } = new();
    public string OpenHours { get; set; } = "06:00 - 22:00";
    public string Description { get; set; } = string.Empty;
}
