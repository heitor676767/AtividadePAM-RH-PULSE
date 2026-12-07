using RH_PULSE.ViewModels;

namespace RH_PULSE
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = new MainPageViewModel();
            BindingContext = _viewModel;
            Title = "Home";
        }
    }
}
