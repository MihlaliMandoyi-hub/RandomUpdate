using Microsoft.Extensions.Logging;
using RandomUpdate.Services;
using RandomUpdate.ViewModels;
using RandomUpdate.Views;

namespace RandomUpdate
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Services - one shared instance for the whole app
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<ThemeService>();

            // ViewModels - a new instance each time a page is created
            builder.Services.AddTransient<TodayViewModel>();
            builder.Services.AddTransient<HabitsViewModel>();
            builder.Services.AddTransient<AddEditHabitViewModel>();
            builder.Services.AddTransient<HistoryViewModel>();
            builder.Services.AddTransient<DayDetailViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            // Views - a new instance each time it's navigated to
            builder.Services.AddTransient<TodayPage>();
            builder.Services.AddTransient<HabitsPage>();
            builder.Services.AddTransient<AddEditHabitPage>();
            builder.Services.AddTransient<HistoryPage>();
            builder.Services.AddTransient<DayDetailPage>();
            builder.Services.AddTransient<SettingsPage>();

            return builder.Build();
        }
    }
}