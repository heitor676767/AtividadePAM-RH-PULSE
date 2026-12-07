using System.Windows.Input;
using RH_PULSE.Views;

namespace RH_PULSE.ViewModels
{
    public class MainPageViewModel : BaseViewModel
    {
        public ICommand EquipeCommand { get; }
        public ICommand PontoCommand { get; }
        public ICommand BeneficiosCommand { get; }
        public ICommand SairCommand { get; }

        public MainPageViewModel()
        {
            EquipeCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(ColaboradoresView)));

            PontoCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(PontoView)));

            BeneficiosCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(BeneficiosView)));

            SairCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(SaidaView)));
        }
    }
}
