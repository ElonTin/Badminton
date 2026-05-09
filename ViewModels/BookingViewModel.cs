using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

[QueryProperty(nameof(CourtId), "courtId")]
[QueryProperty(nameof(SlotTime), "slotTime")]
public partial class BookingViewModel : ObservableObject
{
    private readonly ICourtService _courtService;
    private readonly IBookingService _bookingService;

    [ObservableProperty] private int _courtId;
    [ObservableProperty] private string _slotTime = string.Empty;
    [ObservableProperty] private Court? _court;
    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private ObservableCollection<TimeSlot> _timeSlots = new();
    [ObservableProperty] private TimeSlot? _selectedSlot;
    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private bool _isConfirmed;
    [ObservableProperty] private bool _isLoading;

    public decimal Total => SelectedSlot?.Price ?? 0;
    public string TotalDisplay => $"${Total:0.00}";

    public BookingViewModel(ICourtService courtService, IBookingService bookingService)
    {
        _courtService = courtService;
        _bookingService = bookingService;
    }

    partial void OnCourtIdChanged(int value) => _ = LoadAsync();

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (CourtId <= 0) return;
        IsLoading = true;
        try
        {
            Court = await _courtService.GetCourtByIdAsync(CourtId);
            if (Court != null)
            {
                TimeSlots = new ObservableCollection<TimeSlot>(Court.TimeSlots);
                // Pre-select passed slot
                if (!string.IsNullOrEmpty(SlotTime))
                {
                    var slot = TimeSlots.FirstOrDefault(s => s.Time == SlotTime);
                    if (slot != null) SelectSlotCommand.Execute(slot);
                }
            }
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public void SelectSlot(TimeSlot slot)
    {
        if (!slot.IsAvailable) return;
        foreach (var s in TimeSlots) s.IsSelected = false;
        slot.IsSelected = true;
        SelectedSlot = slot;
        var temp = TimeSlots.ToList();
        TimeSlots = new ObservableCollection<TimeSlot>(temp);
        OnPropertyChanged(nameof(TotalDisplay));
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    public async Task AddToCartAsync()
    {
        if (Court == null || SelectedSlot == null) return;
        var item = new BookingItem
        {
            CourtId = Court.Id,
            CourtName = Court.Name,
            CourtLabel = "Court 01",
            ImageUrl = Court.ImageUrl,
            Date = SelectedDate,
            StartTime = SelectedSlot.Time,
            EndTime = $"{int.Parse(SelectedSlot.Time.Split(':')[0]) + 1:00}:00",
            DurationHours = 1,
            Price = SelectedSlot.Price,
            Status = BookingStatus.Upcoming
        };
        await _bookingService.AddToCartAsync(item);
        IsConfirmed = true;
        await Shell.Current.DisplayAlert("✅ Đã thêm vào giỏ!", $"{Court.Name} - {SelectedSlot.Time}", "OK");
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
}
