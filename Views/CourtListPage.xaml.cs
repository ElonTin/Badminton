using BadmintonApp.ViewModels;

namespace BadmintonApp.Views;

public partial class CourtListPage : ContentPage
{
    private readonly CourtListViewModel _vm;

    public CourtListPage(CourtListViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCourtsCommand.ExecuteAsync(null);
    }
}
