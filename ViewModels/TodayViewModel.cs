using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomUpdate.Models;
using RandomUpdate.Services;
using RandomUpdate.Views;

namespace RandomUpdate.ViewModels
{
    public partial class HabitToday : ObservableObject
    {
        public Habit Habit { get; set; } = new();

        [ObservableProperty]
        private bool isCompleted;
    }

    public partial class TodayViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public TodayViewModel(DatabaseService db)
        {
            _db = db;
        }

        [ObservableProperty]
        private ObservableCollection<HabitToday> todaysHabits = new();

        [ObservableProperty]
        private int selectedMoodScore;

        [ObservableProperty]
        private string moodNote = string.Empty;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isEmpty;

        [ObservableProperty]
        private bool hasHabits;

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                IsLoading = true;

                var habits = await _db.GetActiveHabitsAsync();
                var entries = await _db.GetHabitEntriesForDateAsync(DateTime.Today);
                var mood = await _db.GetMoodEntryForDateAsync(DateTime.Today);

                TodaysHabits.Clear();
                foreach (var habit in habits)
                {
                    var matchingEntry = entries.FirstOrDefault(e => e.HabitId == habit.Id);
                    TodaysHabits.Add(new HabitToday
                    {
                        Habit = habit,
                        IsCompleted = matchingEntry?.IsCompleted ?? false
                    });
                }

                SelectedMoodScore = mood?.MoodScore ?? 0;
                MoodNote = mood?.Note ?? string.Empty;

                IsEmpty = TodaysHabits.Count == 0;
                HasHabits = !IsEmpty;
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

        [RelayCommand]
        private void SetMood(string scoreText)
        {
            if (int.TryParse(scoreText, out var score))
                SelectedMoodScore = score;
        }

        [RelayCommand]
        private async Task ToggleHabitAsync(HabitToday item)
        {
            try
            {
                var entries = await _db.GetHabitEntriesForDateAsync(DateTime.Today);
                var existing = entries.FirstOrDefault(e => e.HabitId == item.Habit.Id);

                var entry = existing ?? new HabitEntry { HabitId = item.Habit.Id, Date = DateTime.Today };
                entry.IsCompleted = item.IsCompleted;

                await _db.SaveHabitEntryAsync(entry);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Save Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task SaveMoodAsync()
        {
            try
            {
                if (SelectedMoodScore == 0)
                {
                    await Shell.Current.DisplayAlert("No mood selected", "Please tap a mood number first.", "OK");
                    return;
                }

                var existing = await _db.GetMoodEntryForDateAsync(DateTime.Today);
                var entry = existing ?? new MoodEntry { Date = DateTime.Today };
                entry.MoodScore = SelectedMoodScore;
                entry.Note = MoodNote;

                await _db.SaveMoodEntryAsync(entry);

                await Shell.Current.DisplayAlert("Saved", "Your mood was saved.", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Save Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task OpenSettingsAsync()
        {
            await Shell.Current.GoToAsync(nameof(SettingsPage));
        }
    }
}