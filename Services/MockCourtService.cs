using BadmintonApp.Models;

namespace BadmintonApp.Services;

public class MockCourtService : ICourtService
{
    private readonly List<Court> _courts = new()
    {
        new Court
        {
            Id = 1,
            Name = "Neon Smash Hub",
            Location = "District 1",
            Address = "Urban Sports Complex, Downtown",
            PricePerHour = 25,
            Distance = 1.2,
            Rating = 4.8,
            ReviewCount = 132,
            ImageUrl = "court_hero.jpg",
            IsLive = true,
            IsFeatured = true,
            Description = "Premium indoor badminton courts with professional lighting and climate control. Perfect for competitive play.",
            Amenities = new() { "Parking", "Cafe", "Lockers" },
            OpenHours = "06:00 - 22:00",
            TimeSlots = GenerateTimeSlots(25m)
        },
        new Court
        {
            Id = 2,
            Name = "Apex Sports Arena",
            Location = "District 3",
            Address = "Apex Sports Hub, District 3",
            PricePerHour = 22,
            Distance = 3.5,
            Rating = 4.6,
            ReviewCount = 98,
            ImageUrl = "court_hero2.jpg",
            IsLive = false,
            IsFeatured = true,
            Description = "State-of-the-art courts with world-class equipment and coaching facilities.",
            Amenities = new() { "Parking", "Showers", "Pro Shop" },
            OpenHours = "07:00 - 23:00",
            TimeSlots = GenerateTimeSlots(22m)
        },
        new Court
        {
            Id = 3,
            Name = "Velocity Sports Club",
            Location = "District 7",
            Address = "Velocity Complex, District 7",
            PricePerHour = 18,
            Distance = 0.8,
            Rating = 4.8,
            ReviewCount = 215,
            ImageUrl = "court_nearby1.jpg",
            IsLive = false,
            IsFeatured = false,
            Description = "Community-friendly courts with flexible booking hours.",
            Amenities = new() { "Parking", "Lockers" },
            OpenHours = "05:00 - 23:00",
            TimeSlots = GenerateTimeSlots(18m)
        },
        new Court
        {
            Id = 4,
            Name = "Urban Smash",
            Location = "District 2",
            Address = "Urban Center, District 2",
            PricePerHour = 20,
            Distance = 2.1,
            Rating = 4.5,
            ReviewCount = 87,
            ImageUrl = "court_nearby2.jpg",
            IsLive = false,
            IsFeatured = false,
            Description = "Modern courts in the heart of the city. Easy parking and great facilities.",
            Amenities = new() { "Parking", "Cafe", "Wifi" },
            OpenHours = "06:00 - 22:00",
            TimeSlots = GenerateTimeSlots(20m)
        },
    };

    private static List<TimeSlot> GenerateTimeSlots(decimal price)
    {
        var slots = new List<TimeSlot>();
        var unavailable = new[] { "09:00", "12:00" };
        for (int h = 9; h <= 20; h++)
        {
            var time = $"{h:00}:00";
            slots.Add(new TimeSlot
            {
                Time = time,
                Price = price,
                IsAvailable = !unavailable.Contains(time),
                IsSelected = false
            });
        }
        return slots;
    }

    public Task<List<Court>> GetFeaturedCourtsAsync() =>
        Task.FromResult(_courts.Where(c => c.IsFeatured).ToList());

    public Task<List<Court>> GetNearbyCourtsAsync() =>
        Task.FromResult(_courts.OrderBy(c => c.Distance).Take(4).ToList());

    public Task<List<Court>> SearchCourtsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Task.FromResult(_courts.ToList());
        var lower = query.ToLower();
        return Task.FromResult(_courts
            .Where(c => c.Name.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                        c.Location.Contains(lower, StringComparison.OrdinalIgnoreCase))
            .ToList());
    }

    public Task<Court?> GetCourtByIdAsync(int id) =>
        Task.FromResult(_courts.FirstOrDefault(c => c.Id == id));
}
