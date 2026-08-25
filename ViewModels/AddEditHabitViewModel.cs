using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomUpdate.Models;
using RandomUpdate.Services;
using System.Xml.Linq;

namespace RandomUpdate.ViewModels
{
    [QueryProperty(nameof(HabitId), "HabitId")]
    public partial class AddEditHabitViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private Habit _habit = new();

        public AddEditHabitViewModel(DatabaseService db)
        {
            _db = db;
        }

        [ObservableProperty]
        private int habitId;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string colorHex = "#6B8F71";

        [ObservableProperty]
        private bool isEditMode;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        partial void OnHabitIdChanged(int value)
        {
            _ = LoadHabitAsync(value);
        }

        private async Task LoadHabitAsync(int id)
        {
            if (id == 0)
            {
                IsEditMode = false;
                _habit = new Habit();
                Name = string.Empty;
                ColorHex = "#6B8F71";
                return;
            }

            var existing = await _db.GetHabitByIdAsync(id);
            if (existing is null)
                return;

            _habit = existing;
            IsEditMode = true;
            Name = existing.Name;
            ColorHex = existing.ColorHex;
        }

        [RelayCommand]
        private void SetColor(string hex)
        {
            ColorHex = hex;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Please enter a habit name.";
                return;
            }

            ErrorMessage = string.Empty;

            _habit.Name = Name.Trim();
            _habit.ColorHex = ColorHex;

            await _db.SaveHabitAsync(_habit);
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task ArchiveAsync()
        {
            if (_habit.Id == 0)
                return;

            await _db.ArchiveHabitAsync(_habit);
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}