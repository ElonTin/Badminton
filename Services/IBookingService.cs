using BadmintonApp.Models;

namespace BadmintonApp.Services;

public interface IBookingService
{
    Task<List<BookingItem>> GetMyBookingsAsync();
    Task<BookingItem> AddBookingAsync(BookingItem item);
    Task<bool> CancelBookingAsync(int id);
    Task<List<BookingItem>> GetCartItemsAsync();
    Task AddToCartAsync(BookingItem item);
    Task RemoveFromCartAsync(int id);
    Task<(decimal subtotal, decimal serviceFee, decimal discount, decimal total)> GetOrderSummaryAsync(string promoCode);
}
