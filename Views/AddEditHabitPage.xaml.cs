using RandomUpdate.ViewModels;

namespace RandomUpdate.Views
{
    public partial class AddEditHabitPage : ContentPage
    {
        public AddEditHabitPage(AddEditHabitViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}