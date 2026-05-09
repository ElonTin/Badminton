namespace BadmintonApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for detail pages (not in tab bar)
        Routing.RegisterRoute("courtdetail", typeof(Views.CourtDetailPage));
        Routing.RegisterRoute("booking", typeof(Views.BookingPage));
        Routing.RegisterRoute("courtlist", typeof(Views.CourtListPage));
    }
}
