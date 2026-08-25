using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using RandomUpdate.Services;

namespace RandomUpdate.ViewModels
{
    // Read-only row shown on the Day Detail screen.
    public class DayHabitEntry
    {
        public string Name { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#6B8F71";
        public bool IsCompleted { get; set; }
    }

    [QueryProperty(nameof(SelectedDate), "SelectedDate")]
    public partial class DayDetailViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public DayDetailViewModel(DatabaseService db)
        {
            _db = db;
        }

        [ObservableProperty]
        private string selectedDate = string.Empty;

        [ObservableProperty]
        private string dateLabel = string.Empty;

        [ObservableProperty]
        private string moodDisplay = "No mood logged";

        [ObservableProperty]
        private string moodNote = string.Empty;

        [ObservableProperty]
        private ObservableCollection<DayHabitEntry> habitEntries = new();

        [ObservableProperty]
        private bool isLoading;

        partial void OnSelectedDateChanged(string value)
        {
            _ = LoadAsync(value);
        }

        private async Task LoadAsync(string dateString)
        {
            if (!DateTime.TryParse(dateString, out var date))
                return;

            IsLoading = true;
            DateLabel = date.ToString("dddd, MMMM d, yyyy");

            var mood = await _db.GetMoodEntryForDateAsync(date);
            if (mood is not null)
            {
                MoodDisplay = $"Mood: {mood.MoodScore} / 5";
                MoodNote = mood.Note ?? string.Empty;
            }
            else
            {
                MoodDisplay = "No mood logged";
                MoodNote = string.Empty;
            }

            var habits = await _db.GetActiveHabitsAsync();
            var entries = await _db.GetHabitEntriesForDateAsync(date);

            HabitEntries.Clear();
            foreach (var habit in habits)
            {
                var match = entries.FirstOrDefault(e => e.HabitId == habit.Id);
                HabitEntries.Add(new DayHabitEntry
                {
                    Name = habit.Name,
                    ColorHex = habit.ColorHex,
                    IsCompleted = match?.IsCompleted ?? false
                });
            }

            IsLoading = false;
        }
    }
}
