using AdoptaProyecto.MVVM.Model;
using PropertyChanged;
using System.Collections.ObjectModel;

namespace AdoptaProyecto.MVVM.ViewModel
{
    // VIEWMODEL: lo que las páginas enseñan y la lógica. Lo usan las DOS páginas (el mismo objeto).
    // [AddINotifyPropertyChangedInterface] = Fody avisa a la vista cada vez que cambia una propiedad.
    // Hace falta aquí para que, al poner MascotaSeleccionada = null, la CollectionView se entere.
    [AddINotifyPropertyChangedInterface]
    public class MascotaViewModel
    {
        // La lista que pinta la CollectionView (ItemsSource="{Binding ColeccionMascotas}").
        // ObservableCollection en vez de List: si haces Add o Remove, la CollectionView
        // se actualiza sola. Con una List normal no se enteraría.
        public ObservableCollection<Mascota> ColeccionMascotas { get; set; }

        // La mascota que tocas en la principal (SelectedItem="{Binding MascotaSeleccionada}").
        // El ? significa que puede valer null (al arrancar no hay ninguna tocada).
        // NO la inicialices con new Mascota(): la app pensaría que ya hay una seleccionada.
        public Mascota? MascotaSeleccionada { get; set; }

        // CONSTRUCTOR: se ejecuta solo al hacer new MascotaViewModel() en la página principal.
        // Su trabajo es dejar el ViewModel listo: crear la lista y meterle las mascotas.
        public MascotaViewModel()
        {
            // new Mascota { Nombre = "...", ... }  = crea una Mascota y le rellena esas propiedades.
            // new ObservableCollection<Mascota> { a, b, c }  = crea la lista y hace Add de a, b y c.
            ColeccionMascotas = new ObservableCollection<Mascota>
            {
                new Mascota { Nombre = "Firulais", Raza = "Labrador", Adopcion = "Disponible para adopción", Imagen = "perro1.jpg" },
                new Mascota { Nombre = "Pelusa",   Raza = "Persa",    Adopcion = "Adoptado",                 Imagen = "perro2.jpg" },
                new Mascota { Nombre = "Max",      Raza = "Beagle",   Adopcion = "Disponible para adopción", Imagen = "perro4.jpg" },
                // Luna no tiene foto (no hay imagen en Resources/Images): su tarjeta sale sin imagen.
                new Mascota { Nombre = "Luna",     Raza = "Siamés",   Adopcion = "Adoptado" }
            };
        }
    }
}
