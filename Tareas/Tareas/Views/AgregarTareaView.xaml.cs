namespace Tareas.Views;
using Tareas.ViewModels;

public partial class AgregarTareaView : ContentPage
{
	public AgregarTareaView()
	{
		InitializeComponent();
	}
	public AgregarTareaView(MenuTareaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}