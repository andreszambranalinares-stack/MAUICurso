using Microsoft.Extensions.DependencyInjection;
using NavegacionDEMO.MVVM.Views;

namespace NavegacionDEMO
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new PPrincView()));
        }
    }
}