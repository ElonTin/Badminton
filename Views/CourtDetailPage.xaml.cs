using BadmintonApp.ViewModels;

namespace BadmintonApp.Views;

public partial class CourtDetailPage : ContentPage
{
    private readonly CourtDetailViewModel _vm;

    public CourtDetailPage(CourtDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCourtCommand.ExecuteAsync(null);
    }
}
