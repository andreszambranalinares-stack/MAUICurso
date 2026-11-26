namespace Tareas.Views;

using Tareas.ViewModels;
using Tareas.Model;
using Tareas.Views;
public partial class MenuTareaView : ContentPage
{
	private MenuTareaViewModel vm;
    public MenuTareaView()
	{
		InitializeComponent();
		vm = new MenuTareaViewModel();
        BindingContext = vm;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
         Navigation.PushAsync(new AgregarTareaView(vm));
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {

    }
}