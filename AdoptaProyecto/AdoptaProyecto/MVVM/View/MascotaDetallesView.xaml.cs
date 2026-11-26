using AdoptaProyecto.MVVM.ViewModel;

namespace AdoptaProyecto.MVVM.View;

// CÓDIGO DE LA PÁGINA DE DETALLE.
public partial class MascotaDetallesView : ContentPage
{
    // Guardamos el ViewModel en un CAMPO de la clase.
    // El parámetro del constructor solo existe DENTRO del constructor;
    // si no lo copias a un campo, en los métodos de los botones no se puede usar
    // (ese era el fallo: usabas "viewModel" en Button_Clicked2 y no existía ahí).
    private MascotaViewModel viewModel;

    // Recibe el ViewModel que le pasa la página principal (el MISMO objeto, no uno nuevo).
    public MascotaDetallesView(MascotaViewModel viewModel)
    {
        InitializeComponent();

        // this.viewModel = el campo de arriba;  viewModel = el parámetro que llega.
        this.viewModel = viewModel;

        // Los {Binding MascotaSeleccionada.X} del XAML se buscan en este ViewModel.
        BindingContext = viewModel;
    }

    // Botón "Volver y seguir mirando": quita esta página de la pila y vuelve a la principal.
    private async void Volver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();

        // Quitamos la selección DESPUÉS de volver (esta página ya no se ve).
        // Si no, la mascota sigue "seleccionada" en la lista, y si la tocas otra vez
        // NO salta SelectionChanged (la selección no ha cambiado): no podrías volver a entrar.
        viewModel.MascotaSeleccionada = null;
    }

    // Botón "Adoptar": cambia el estado de la mascota y vuelve a la lista.
    private async void Adoptar_Clicked(object sender, EventArgs e)
    {
        // Seguridad: si por lo que sea no hay mascota, no hacemos nada.
        if (viewModel.MascotaSeleccionada == null) return;

        // Si ya estaba adoptada, avisamos y salimos sin cambiar nada.
        if (viewModel.MascotaSeleccionada.Adopcion == "Adoptado")
        {
            await DisplayAlertAsync("Adopción", "Esta mascota ya está adoptada", "Aceptar");
            return;
        }

        // LA LÍNEA IMPORTANTE: cambiamos la propiedad Adopcion de ESA mascota.
        // Como Mascota tiene [AddINotifyPropertyChangedInterface] (Fody), al cambiarla
        // se lanza el aviso PropertyChanged y TODOS los controles enlazados a Adopcion
        // se actualizan solos: el Label y el CheckBox de aquí, y el Label de la tarjeta
        // de fuera (es el mismo objeto Mascota que está dentro de ColeccionMascotas).
        viewModel.MascotaSeleccionada.Adopcion = "Adoptado";

        await DisplayAlertAsync("Adopción", "¡Gracias por adoptar a esta mascota!", "Aceptar");

        // Volvemos a la lista para ver el texto "Adoptado" en su tarjeta
        // y quitamos la selección (mismo motivo que en Volver_Clicked).
        await Navigation.PopAsync();
        viewModel.MascotaSeleccionada = null;
    }
}
