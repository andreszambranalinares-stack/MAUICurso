
using NavegacionDEMO.MVVM.ViewModels;
namespace NavegacionDEMO.MVVM.Views;

public partial class PPrincView : ContentPage
{
	private PPrincViewModel vm;
	public PPrincView()
	{
		InitializeComponent();
        vm = new PPrincViewModel();
        BindingContext = vm;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new SpagView(vm));

    }
}