using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

public partial class MyBookingsViewModel : ObservableObject
{
    private readonly IBookingService _bookingService;

    [ObservableProperty] private ObservableCollection<BookingItem> _upcomingBookings = new();
    [ObservableProperty] private ObservableCollection<BookingItem> _completedBookings = new();
    [ObservableProperty] private ObservableCollection<BookingItem> _cancelledBookings = new();
    [ObservableProperty] private int _selectedTabIndex;
    [ObservableProperty] private bool _isLoading;

    public MyBookingsViewModel(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [RelayCommand]
    public async Task LoadBookingsAsync()
    {
        IsLoading = true;
        try
        {
            var all = await _bookingService.GetMyBookingsAsync();
            UpcomingBookings = new ObservableCollection<BookingItem>(all.Where(b => b.Status == BookingStatus.Upcoming));
            CompletedBookings = new ObservableCollection<BookingItem>(all.Where(b => b.Status == BookingStatus.Completed));
            CancelledBookings = new ObservableCollection<BookingItem>(all.Where(b => b.Status == BookingStatus.Cancelled));
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public async Task CancelBookingAsync(BookingItem item)
    {
        var confirm = await Shell.Current.DisplayAlert("Huỷ đặt sân", $"Bạn có chắc muốn huỷ {item.CourtName}?", "Huỷ đặt", "Không");
        if (!confirm) return;
        await _bookingService.CancelBookingAsync(item.Id);
        await LoadBookingsAsync();
    }
}
