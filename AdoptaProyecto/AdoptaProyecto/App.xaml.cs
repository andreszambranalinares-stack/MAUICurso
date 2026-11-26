using Microsoft.Extensions.DependencyInjection;
using AdoptaProyecto.MVVM.View;
namespace AdoptaProyecto
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MascotaViewPrincipal()));
        }
    }
}