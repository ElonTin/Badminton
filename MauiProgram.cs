using BadmintonApp.Services;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace BadmintonApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<ICourtService, MockCourtService>();
        builder.Services.AddSingleton<IBookingService, MockBookingService>();

        // ViewModels
        builder.Services.AddTransient<ViewModels.HomeViewModel>();
        builder.Services.AddTransient<ViewModels.CourtListViewModel>();
        builder.Services.AddTransient<ViewModels.CourtDetailViewModel>();
        builder.Services.AddTransient<ViewModels.BookingViewModel>();
        builder.Services.AddTransient<ViewModels.MyBookingsViewModel>();
        builder.Services.AddTransient<ViewModels.CheckoutViewModel>();
        builder.Services.AddTransient<ViewModels.ProfileViewModel>();

        // Pages
        builder.Services.AddTransient<Views.HomePage>();
        builder.Services.AddTransient<Views.CourtListPage>();
        builder.Services.AddTransient<Views.CourtDetailPage>();
        builder.Services.AddTransient<Views.BookingPage>();
        builder.Services.AddTransient<Views.MyBookingsPage>();
        builder.Services.AddTransient<Views.CheckoutPage>();
        builder.Services.AddTransient<Views.ProfilePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
