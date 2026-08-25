namespace RandomUpdate.Services
{
    public class ThemeService
    {
        private const string ThemeKey = "app_theme";

        // Returns "Light", "Dark", or "System"
        public string GetSavedTheme()
        {
            return Preferences.Default.Get(ThemeKey, "System");
        }

        public void SaveTheme(string theme)
        {
            Preferences.Default.Set(ThemeKey, theme);
            ApplyTheme(theme);
        }

        public void ApplyTheme(string theme)
        {
            Application.Current!.UserAppTheme = theme switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified // follows system setting
            };
        }
    }
}