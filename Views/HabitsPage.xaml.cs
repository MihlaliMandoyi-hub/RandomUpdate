using RandomUpdate.ViewModels;

namespace RandomUpdate.Views
{
    public partial class HabitsPage : ContentPage
    {
        private readonly HabitsViewModel _viewModel;

        public HabitsPage(HabitsViewModel viewModel)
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
    }
}