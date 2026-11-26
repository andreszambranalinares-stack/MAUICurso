using System.Globalization;

namespace AdoptaProyecto.MVVM.Converters
{
    // QUÉ ES UN CONVERTER
    // Un "traductor" que se mete EN MEDIO de un binding cuando el tipo del dato
    // no coincide con el tipo que pide el control.
    //
    //   ViewModel (string Adopcion)  --Convert-->  Control (bool IsChecked)
    //   ViewModel (string Adopcion)  <--ConvertBack--  Control (solo si el binding es TwoWay)
    //
    // Aquí: el CheckBox del detalle necesita un bool, pero Adopcion es un texto.
    //   "Adoptado"                 -> true  (CheckBox marcado)
    //   "Disponible para adopción" -> false (CheckBox sin marcar)
    //
    // PASOS PARA USAR UN CONVERTER (los 3 hacen falta):
    //   1. Esta clase, que implementa IValueConverter (Convert y ConvertBack).
    //   2. Registrarla en App.xaml con una x:Key:  <conv:AdopcionABoolConverter x:Key="AdopcionABool" />
    //   3. Usarla en el binding:  {Binding MascotaSeleccionada.Adopcion, Converter={StaticResource AdopcionABool}}
    public class AdopcionABoolConverter : IValueConverter
    {
        // Del ViewModel a la vista: string -> bool.
        // "value" es lo que vale la propiedad enlazada (aquí, el texto de Adopcion).
        // Lo que devuelvas es lo que recibe el control (aquí, IsChecked del CheckBox).
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string texto = (string)value!;
            return texto == "Adoptado";
        }

        // De la vista al ViewModel: bool -> string.
        // Solo se llama si el binding es TwoWay y el usuario cambia el control.
        // En este proyecto el CheckBox está desactivado, así que nunca se llama,
        // pero IValueConverter obliga a escribirlo.
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool adoptado = (bool)value!;
            if (adoptado)
                return "Adoptado";
            else
                return "Disponible para adopción";
        }
    }
}
