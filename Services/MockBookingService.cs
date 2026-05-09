using BadmintonApp.Models;

namespace BadmintonApp.Services;

public class MockBookingService : IBookingService
{
    private readonly List<BookingItem> _cart = new();
    private readonly List<BookingItem> _bookings = new()
    {
        new BookingItem
        {
            Id = 1, CourtId = 1, CourtName = "Neon Strike Arena", CourtLabel = "Court 01",
            ImageUrl = "court_hero.jpg",
            Date = new DateTime(2023, 10, 24), StartTime = "18:00", EndTime = "20:00",
            DurationHours = 2, Price = 48, Status = BookingStatus.Upcoming
        },
        new BookingItem
        {
            Id = 2, CourtId = 2, CourtName = "Apex Sports Hub", CourtLabel = "Court 04",
            ImageUrl = "court_hero2.jpg",
            Date = new DateTime(2023, 10, 26), StartTime = "19:00", EndTime = "20:00",
            DurationHours = 1, Price = 22, Status = BookingStatus.Upcoming
        },
        new BookingItem
        {
            Id = 3, CourtId = 3, CourtName = "Velocity Sports Club", CourtLabel = "Court 02",
            ImageUrl = "court_nearby1.jpg",
            Date = new DateTime(2023, 10, 15), StartTime = "08:00", EndTime = "10:00",
            DurationHours = 2, Price = 36, Status = BookingStatus.Completed
        },
        new BookingItem
        {
            Id = 4, CourtId = 4, CourtName = "Urban Smash", CourtLabel = "Court 01",
            ImageUrl = "court_nearby2.jpg",
            Date = new DateTime(2023, 10, 10), StartTime = "17:00", EndTime = "18:00",
            DurationHours = 1, Price = 20, Status = BookingStatus.Cancelled
        },
    };

    private static readonly Dictionary<string, decimal> _promoCodes = new()
    {
        { "PROMO_10", 0.10m },
        { "SMASH20", 0.20m }
    };

    public Task<List<BookingItem>> GetMyBookingsAsync() => Task.FromResult(_bookings.ToList());

    public Task<BookingItem> AddBookingAsync(BookingItem item)
    {
        item.Id = _bookings.Count + 1;
        _bookings.Add(item);
        return Task.FromResult(item);
    }

    public Task<bool> CancelBookingAsync(int id)
    {
        var booking = _bookings.FirstOrDefault(b => b.Id == id);
        if (booking != null) booking.Status = BookingStatus.Cancelled;
        return Task.FromResult(booking != null);
    }

    public Task<List<BookingItem>> GetCartItemsAsync() => Task.FromResult(_cart.ToList());

    public Task AddToCartAsync(BookingItem item)
    {
        item.Id = _cart.Count + 100;
        _cart.Add(item);
        return Task.CompletedTask;
    }

    public Task RemoveFromCartAsync(int id)
    {
        var item = _cart.FirstOrDefault(c => c.Id == id);
        if (item != null) _cart.Remove(item);
        return Task.CompletedTask;
    }

    public Task<(decimal subtotal, decimal serviceFee, decimal discount, decimal total)> GetOrderSummaryAsync(string promoCode)
    {
        decimal subtotal = _cart.Sum(c => c.Price);
        decimal serviceFee = Math.Round(subtotal * 0.05m, 2);
        decimal discount = 0;

        if (!string.IsNullOrWhiteSpace(promoCode) && _promoCodes.TryGetValue(promoCode.ToUpper(), out var rate))
            discount = Math.Round(subtotal * rate, 2);

        decimal total = subtotal + serviceFee - discount;
        return Task.FromResult((subtotal, serviceFee, discount, total));
    }
}
