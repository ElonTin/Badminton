using BadmintonApp.ViewModels;

namespace BadmintonApp.Views;

public partial class BookingPage : ContentPage
{
    private readonly BookingViewModel _vm;

    public BookingPage(BookingViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }
}
