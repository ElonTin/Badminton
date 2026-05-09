using BadmintonApp.ViewModels;

namespace BadmintonApp.Views;

public partial class CheckoutPage : ContentPage
{
    private readonly CheckoutViewModel _vm;

    public CheckoutPage(CheckoutViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCartCommand.ExecuteAsync(null);
    }
}
