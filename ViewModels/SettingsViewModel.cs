using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomUpdate.Services;

namespace RandomUpdate.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ThemeService _themeService;

        public SettingsViewModel(ThemeService themeService)
        {
            _themeService = themeService;
            SelectedTheme = _themeService.GetSavedTheme();
        }

        [ObservableProperty]
        private string selectedTheme = "System";

        [RelayCommand]
        private void SetTheme(string theme)
        {
            SelectedTheme = theme;
            _themeService.SaveTheme(theme);
        }
    }
}