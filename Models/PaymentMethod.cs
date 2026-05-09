namespace BadmintonApp.Models;

public class PaymentMethod
{
    public string Name { get; set; } = string.Empty;
    public string SubText { get; set; } = string.Empty;  // e.g. "Bal: $120.00" or "**** 4242"
    public string Icon { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public PaymentType Type { get; set; }
}

public enum PaymentType
{
    Wallet,
    CreditCard
}
