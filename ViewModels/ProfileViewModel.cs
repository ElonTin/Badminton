using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadmintonApp.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    [ObservableProperty] private string _userName = "Alex";
    [ObservableProperty] private string _userEmail = "alex@smashpro.com";
    [ObservableProperty] private int _totalBookings = 24;
    [ObservableProperty] private int _totalHours = 48;
    [ObservableProperty] private string _memberSince = "Jan 2023";

    [RelayCommand]
    public async Task EditProfileAsync()
    {
        await Shell.Current.DisplayAlert("Chỉnh sửa hồ sơ", "Tính năng đang phát triển.", "OK");
    }

    [RelayCommand]
    public async Task NavigateAsync(string route)
    {
        await Shell.Current.DisplayAlert(route, "Tính năng đang phát triển.", "OK");
    }
}
