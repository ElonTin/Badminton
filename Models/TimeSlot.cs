namespace BadmintonApp.Models;

public class TimeSlot
{
    public string Time { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public bool IsSelected { get; set; }
    public decimal Price { get; set; }
}
