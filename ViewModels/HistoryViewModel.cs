using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomUpdate.Services;
using RandomUpdate.Views;

namespace RandomUpdate.ViewModels
{
    public class CalendarDay
    {
        public DateTime? Date { get; set; }
        public string DayLabel { get; set; } = string.Empty;
        public bool HasActivity { get; set; }
        public bool IsPlaceholder { get; set; }
    }

    public partial class HistoryViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private DateTime _currentMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);

        public HistoryViewModel(DatabaseService db)
        {
            _db = db;
        }

        [ObservableProperty]
        private string monthLabel = string.Empty;

        [ObservableProperty]
        private ObservableCollection<CalendarDay> days = new();

        [ObservableProperty]
        private bool isLoading;

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                IsLoading = true;
                MonthLabel = _currentMonth.ToString("MMMM yyyy");

                var monthStart = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                var monthEndExclusive = monthStart.AddMonths(1);

                var habitEntries = await _db.GetHabitEntriesInRangeAsync(monthStart, monthEndExclusive);
                var moodEntries = await _db.GetMoodEntriesInRangeAsync(monthStart, monthEndExclusive);

                var activeDates = new HashSet<DateTime>();
                foreach (var entry in habitEntries.Where(e => e.IsCompleted))
                    activeDates.Add(entry.Date);
                foreach (var mood in moodEntries)
                    activeDates.Add(mood.Date);

                BuildDays(monthStart, activeDates);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Load Error", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void BuildDays(DateTime monthStart, HashSet<DateTime> activeDates)
        {
            Days.Clear();

            int leadingBlanks = (int)monthStart.DayOfWeek;
            for (int i = 0; i < leadingBlanks; i++)
                Days.Add(new CalendarDay { IsPlaceholder = true });

            int daysInMonth = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(monthStart.Year, monthStart.Month, day);
                Days.Add(new CalendarDay
                {
                    Date = date,
                    DayLabel = day.ToString(),
                    HasActivity = activeDates.Contains(date)
                });
            }
        }

        [RelayCommand]
        private async Task PreviousMonthAsync()
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            await LoadAsync();
        }

        [RelayCommand]
        private async Task NextMonthAsync()
        {
            _currentMonth = _currentMonth.AddMonths(1);
            await LoadAsync();
        }

        [RelayCommand]
        private async Task SelectDayAsync(CalendarDay day)
        {
            if (day.IsPlaceholder || day.Date is null)
                return;

            var dateString = day.Date.Value.ToString("yyyy-MM-dd");
            await Shell.Current.GoToAsync($"{nameof(DayDetailPage)}?SelectedDate={dateString}");
        }
    }
}
