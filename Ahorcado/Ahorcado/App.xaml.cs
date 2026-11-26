using Ahorcado.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Ahorcado
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new DiseñoAhorcado());
        }
    }
}