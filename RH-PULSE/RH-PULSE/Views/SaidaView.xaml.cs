namespace RH_PULSE.Views
{
    public partial class SaidaView : ContentPage
    {
        public SaidaView()
        {
            InitializeComponent();
        }
        private async void OnVoltarHomeClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
