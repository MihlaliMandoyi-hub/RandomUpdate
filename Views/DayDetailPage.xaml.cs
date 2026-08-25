using RandomUpdate.ViewModels;

namespace RandomUpdate.Views
{
    public partial class DayDetailPage : ContentPage
    {
        public DayDetailPage(DayDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}