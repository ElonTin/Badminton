using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly ICourtService _courtService;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<Court> _featuredCourts = new();
    [ObservableProperty] private ObservableCollection<Court> _nearbyCourts = new();

    public HomeViewModel(ICourtService courtService)
    {
        _courtService = courtService;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var featured = await _courtService.GetFeaturedCourtsAsync();
            var nearby = await _courtService.GetNearbyCourtsAsync();

            FeaturedCourts = new ObservableCollection<Court>(featured);
            NearbyCourts = new ObservableCollection<Court>(nearby);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task NavigateToCourtDetailAsync(Court court)
    {
        await Shell.Current.GoToAsync($"courtdetail?courtId={court.Id}");
    }

    [RelayCommand]
    public async Task NavigateToCourtListAsync()
    {
        await Shell.Current.GoToAsync("courtlist");
    }

    [RelayCommand]
    public async Task SearchAsync()
    {
        if (!string.IsNullOrWhiteSpace(SearchQuery))
            await Shell.Current.GoToAsync($"courtlist?query={Uri.EscapeDataString(SearchQuery)}");
    }
}
