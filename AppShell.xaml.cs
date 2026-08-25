using RandomUpdate.Views;

namespace RandomUpdate
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddEditHabitPage), typeof(AddEditHabitPage));
            Routing.RegisterRoute(nameof(DayDetailPage), typeof(DayDetailPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        }
    }
}