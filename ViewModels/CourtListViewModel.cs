using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

[QueryProperty(nameof(InitialQuery), "query")]
public partial class CourtListViewModel : ObservableObject
{
    private readonly ICourtService _courtService;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private string _initialQuery = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<Court> _courts = new();
    [ObservableProperty] private bool _isEmpty;

    public CourtListViewModel(ICourtService courtService)
    {
        _courtService = courtService;
    }

    partial void OnInitialQueryChanged(string value)
    {
        SearchQuery = value;
        _ = SearchCourtsAsync();
    }

    [RelayCommand]
    public async Task LoadCourtsAsync()
    {
        IsLoading = true;
        try
        {
            var results = await _courtService.SearchCourtsAsync(SearchQuery);
            Courts = new ObservableCollection<Court>(results);
            IsEmpty = Courts.Count == 0;
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public async Task SearchCourtsAsync()
    {
        IsLoading = true;
        try
        {
            var results = await _courtService.SearchCourtsAsync(SearchQuery);
            Courts = new ObservableCollection<Court>(results);
            IsEmpty = Courts.Count == 0;
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public async Task NavigateToDetailAsync(Court court)
    {
        await Shell.Current.GoToAsync($"courtdetail?courtId={court.Id}");
    }

    [RelayCommand]
    public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
}
