using VistasModelo.MVVM.ViewModels;
namespace VistasModelo.MVVM.Views;


public partial class CommandView : ContentPage
{
	public CommandView()
	{
		InitializeComponent();
        BindingContext = new CommandViewModel(); 
    }
}