using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;
using Tareas.ViewModels;
using Tareas.Views;

namespace Tareas
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MenuTareaView()));
        }
    }
}