using RandomUpdate.ViewModels;

namespace RandomUpdate.Views
{
    public partial class TodayPage : ContentPage
    {
        private readonly TodayViewModel _viewModel;

        public TodayPage(TodayViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }

        private void OnHabitCheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is HabitToday item)
            {
                _viewModel.ToggleHabitCommand.Execute(item);
            }
        }
    }
}