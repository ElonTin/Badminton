using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

[QueryProperty(nameof(CourtId), "courtId")]
public partial class CourtDetailViewModel : ObservableObject
{
    private readonly ICourtService _courtService;

    [ObservableProperty] private int _courtId;
    [ObservableProperty] private Court? _court;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _isFavorite;
    [ObservableProperty] private ObservableCollection<TimeSlot> _timeSlots = new();
    [ObservableProperty] private TimeSlot? _selectedSlot;
    [ObservableProperty] private int _selectedSlotCount;

    public CourtDetailViewModel(ICourtService courtService)
    {
        _courtService = courtService;
    }

    partial void OnCourtIdChanged(int value) => _ = LoadCourtAsync();

    [RelayCommand]
    public async Task LoadCourtAsync()
    {
        if (CourtId <= 0) return;
        IsLoading = true;
        try
        {
            Court = await _courtService.GetCourtByIdAsync(CourtId);
            if (Court != null)
            {
                TimeSlots = new ObservableCollection<TimeSlot>(Court.TimeSlots);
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
        SelectedSlotCount = 1;
        // Refresh collection
        var temp = TimeSlots.ToList();
        TimeSlots = new ObservableCollection<TimeSlot>(temp);
    }

    [RelayCommand]
    public void ToggleFavorite() => IsFavorite = !IsFavorite;

    [RelayCommand]
    public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");

    [RelayCommand]
    public async Task NavigateToBookingAsync()
    {
        if (Court == null) return;
        await Shell.Current.GoToAsync($"booking?courtId={Court.Id}&slotTime={SelectedSlot?.Time ?? ""}");
    }

    public string TotalDisplay => SelectedSlot != null
        ? $"${SelectedSlot.Price * SelectedSlotCount:0.00}"
        : "$0.00";

    public bool HasSelectedSlot => SelectedSlot != null;
}
