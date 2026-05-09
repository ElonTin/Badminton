using BadmintonApp.Models;
using BadmintonApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BadmintonApp.ViewModels;

public partial class CheckoutViewModel : ObservableObject
{
    private readonly IBookingService _bookingService;

    [ObservableProperty] private ObservableCollection<BookingItem> _cartItems = new();
    [ObservableProperty] private string _promoCode = string.Empty;
    [ObservableProperty] private decimal _subtotal;
    [ObservableProperty] private decimal _serviceFee;
    [ObservableProperty] private decimal _discount;
    [ObservableProperty] private decimal _total;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _appliedPromo = string.Empty;

    [ObservableProperty]
    private ObservableCollection<PaymentMethod> _paymentMethods = new()
    {
        new PaymentMethod { Name = "Smash Wallet", SubText = "Bal: $120.00", Icon = "💳", IsSelected = true, Type = PaymentType.Wallet },
        new PaymentMethod { Name = "Credit Card", SubText = "**** 4242", Icon = "💳", IsSelected = false, Type = PaymentType.CreditCard }
    };

    public string SubtotalDisplay => $"${Subtotal:0.00}";
    public string ServiceFeeDisplay => $"${ServiceFee:0.00}";
    public string DiscountDisplay => $"-${Discount:0.00}";
    public string TotalDisplay => $"${Total:0.00}";
    public bool HasDiscount => Discount > 0;

    public CheckoutViewModel(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [RelayCommand]
    public async Task LoadCartAsync()
    {
        IsLoading = true;
        try
        {
            var items = await _bookingService.GetCartItemsAsync();
            CartItems = new ObservableCollection<BookingItem>(items);
            await RefreshSummaryAsync();
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    public async Task RemoveItemAsync(BookingItem item)
    {
        await _bookingService.RemoveFromCartAsync(item.Id);
        CartItems.Remove(item);
        await RefreshSummaryAsync();
    }

    [RelayCommand]
    public async Task ApplyPromoAsync()
    {
        AppliedPromo = PromoCode;
        await RefreshSummaryAsync();
    }

    [RelayCommand]
    public void SelectPaymentMethod(PaymentMethod method)
    {
        foreach (var m in PaymentMethods) m.IsSelected = false;
        method.IsSelected = true;
        OnPropertyChanged(nameof(PaymentMethods));
    }

    [RelayCommand]
    public async Task ConfirmPaymentAsync()
    {
        if (!CartItems.Any())
        {
            await Shell.Current.DisplayAlert("Giỏ trống", "Vui lòng thêm sân trước khi thanh toán.", "OK");
            return;
        }
        await Shell.Current.DisplayAlert("🎉 Thanh toán thành công!", $"Tổng: {TotalDisplay}\nChúc bạn chơi vui!", "OK");
    }

    private async Task RefreshSummaryAsync()
    {
        var (sub, fee, disc, tot) = await _bookingService.GetOrderSummaryAsync(AppliedPromo);
        Subtotal = sub; ServiceFee = fee; Discount = disc; Total = tot;
        OnPropertyChanged(nameof(SubtotalDisplay));
        OnPropertyChanged(nameof(ServiceFeeDisplay));
        OnPropertyChanged(nameof(DiscountDisplay));
        OnPropertyChanged(nameof(TotalDisplay));
        OnPropertyChanged(nameof(HasDiscount));
    }
}
