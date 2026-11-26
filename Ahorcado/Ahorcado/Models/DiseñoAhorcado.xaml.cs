namespace Ahorcado.Models;

public partial class DiseñoAhorcado : ContentPage
{

	Ahorcado ahorcado = new Ahorcado();
	public DiseñoAhorcado()
	{
		InitializeComponent();
		ahorcado.numeroErrores = 0;
		ahorcado.palabraAcertar = "Patata";
		ahorcado.palabraSecreta = "_ _ _ _ _ _ ";
		ahorcado.ImagenAhorcado = "img0.jpg";
		
		BindingContext = ahorcado;



	}
	private void Button_Clicked(object sender, EventArgs e)
	{

		Button botonPulsado = (Button)sender;
		if (ahorcado.numeroErrores < 6)
		{
			ahorcado.numeroErrores++;
			ahorcado.ImagenAhorcado = $"img{ahorcado.numeroErrores}.jpg";
		}


		botonPulsado.IsEnabled = false;

	}

	private void btnReset_Clicked(object sender, EventArgs e)
	{


        ahorcado.palabraSecreta = ahorcado.PalabraGuiones;
        ahorcado.numeroErrores = 0;
        ahorcado.ImagenAhorcado = $"img{ahorcado.numeroErrores}.jpg";

        foreach (var child in flexLayout.Children)
		{
			if(child is Button b)
			{
				b.IsEnabled = true;
			}
		}
	
	}
}
