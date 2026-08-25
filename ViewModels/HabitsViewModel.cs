using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomUpdate.Models;
using RandomUpdate.Services;

namespace RandomUpdate.ViewModels
{
    // Pairs a Habit with its current streak count for display.
    public class HabitWithStreak
    {
        public Habit Habit { get; set; } = new();
        public int Streak { get; set; }
        public string StreakLabel => Streak switch
        {
            0 => "No streak yet",
            1 => "1 day streak",
            _ => $"{Streak} day streak"
        };
    }

    public partial class HabitsViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public HabitsViewModel(DatabaseService db)
        {
            _db = db;
        }

        [ObservableProperty]
        private ObservableCollection<HabitWithStreak> habits = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isEmpty;

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                IsLoading = true;

                var result = await _db.GetActiveHabitsAsync();

                Habits.Clear();
                foreach (var habit in result)
                {
                    var streak = await _db.GetCurrentStreakAsync(habit.Id);
                    Habits.Add(new HabitWithStreak { Habit = habit, Streak = streak });
                }

                IsEmpty = Habits.Count == 0;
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
        private async Task AddHabitAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.AddEditHabitPage));
        }

        [RelayCommand]
        private async Task EditHabitAsync(HabitWithStreak item)
        {
            await Shell.Current.GoToAsync($"{nameof(Views.AddEditHabitPage)}?HabitId={item.Habit.Id}");
        }
    }
}