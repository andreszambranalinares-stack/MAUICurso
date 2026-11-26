using NavegacionDEMO.MVVM.ViewModels;
namespace NavegacionDEMO.MVVM.Views;


public partial class SpagView : ContentPage
{
	public SpagView()
	{
		InitializeComponent();
	}


	public SpagView(PPrincViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

	private void Button_Clicked(object sender, EventArgs e)
    {

    }
}