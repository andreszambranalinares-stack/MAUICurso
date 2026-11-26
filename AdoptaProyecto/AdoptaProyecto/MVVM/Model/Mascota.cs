using PropertyChanged;

namespace AdoptaProyecto.MVVM.Model
{
    // MODEL: solo los DATOS de una mascota. Sin lógica y sin nada de la pantalla.
    //
    // [AddINotifyPropertyChangedInterface] (Fody): cada vez que cambias una propiedad
    // (por ejemplo Adopcion = "Adoptado"), avisa a todos los controles enlazados
    // a esa propiedad para que se repinten. SIN ESTO, al pulsar "Adoptar" el dato
    // cambiaría pero en la pantalla seguiría poniendo "Disponible para adopción".
    [AddINotifyPropertyChangedInterface]
    public class Mascota
    {
        public string Nombre { get; set; } = "";
        public string Raza { get; set; } = "";

        // "Disponible para adopción" o "Adoptado". Es el texto que sale en la tarjeta.
        public string Adopcion { get; set; } = "";

        // Nombre del archivo de imagen que está en Resources/Images (p. ej. "perro1.jpg").
        public string Imagen { get; set; } = "";
    }
}
