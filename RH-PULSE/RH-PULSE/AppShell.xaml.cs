using RH_PULSE.Views;

namespace RH_PULSE
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ColaboradoresView), typeof(ColaboradoresView));
            Routing.RegisterRoute(nameof(PontoView), typeof(PontoView));
            Routing.RegisterRoute(nameof(BeneficiosView), typeof(BeneficiosView));
            Routing.RegisterRoute(nameof(SaidaView), typeof(SaidaView));

            string usuario = Preferences.Get("UsuarioUsername", "Heitor Sousa • RH Pulse");
            lblLogin.Text = usuario;
        }
    }
}
