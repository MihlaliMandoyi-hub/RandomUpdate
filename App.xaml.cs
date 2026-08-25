using RandomUpdate.Services;

namespace RandomUpdate
{
    public partial class App : Application
    {
        public App(ThemeService themeService)
        {
            InitializeComponent();
            MainPage = new AppShell();

            themeService.ApplyTheme(themeService.GetSavedTheme());
        }
    }
}