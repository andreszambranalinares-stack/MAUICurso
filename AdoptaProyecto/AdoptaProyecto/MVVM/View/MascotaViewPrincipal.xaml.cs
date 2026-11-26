using AdoptaProyecto.MVVM.ViewModel;

namespace AdoptaProyecto.MVVM.View;

// CÓDIGO DE LA PÁGINA PRINCIPAL (la "View" en C#).
// Aquí solo hay dos cosas: conectar la página con el ViewModel y navegar.
// La lógica (la lista, qué mascota está seleccionada) vive en el ViewModel.
public partial class MascotaViewPrincipal : ContentPage
{
    // Guardamos el ViewModel en un campo para poder usarlo en los eventos de abajo
    // y para PASÁRSELO a la página de detalle.
    private MascotaViewModel viewModel;

    // Constructor de la PÁGINA: se ejecuta al hacer new MascotaViewPrincipal() en App.xaml.cs
    public MascotaViewPrincipal()
    {
        // 1. Dibuja lo que hay en el .xaml
        InitializeComponent();

        // 2. Crea el ViewModel. Esto ejecuta el CONSTRUCTOR de MascotaViewModel,
        //    que es quien rellena la lista con las 4 mascotas.
        viewModel = new MascotaViewModel();

        // 3. Le dice a la página: "los {Binding ...} del XAML búscalos en este objeto".
        //    Sin esta línea la CollectionView sale vacía (no encuentra ColeccionMascotas).
        BindingContext = viewModel;
    }

    // Salta cada vez que cambia la selección de la CollectionView.
    // Cuando salta, el SelectedItem ya ha guardado la mascota en viewModel.MascotaSeleccionada.
    private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Si la selección se ha quitado (vale null) no navegamos.
        // Pasa cuando los botones del detalle ponen MascotaSeleccionada = null al volver:
        // ese cambio también hace saltar este evento, y sin este if intentaría abrir
        // un detalle sin mascota.
        if (viewModel.MascotaSeleccionada == null) return;

        // Abrimos el detalle y le pasamos EL MISMO viewModel (no uno nuevo).
        // Así el detalle sabe qué mascota has tocado: mira MascotaSeleccionada del mismo objeto.
        await Navigation.PushAsync(new MascotaDetallesView(viewModel));
    }
}
