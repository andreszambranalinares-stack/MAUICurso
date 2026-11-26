using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using Tareas.Model;
namespace Tareas.ViewModels
{
   
    public class MenuTareaViewModel
    {
        public ObservableCollection<Tarea> Tareas { get; set; }
        public MenuTareaViewModel()
        {
            Tareas = new ObservableCollection<Tarea>
            {
              new Tarea { nombre = "Aprender .NET MAUI", categoria = new Categoria("Estudio"), completada = false },
              new Tarea { nombre = "Ver tutoriales de C#", categoria = new Categoria("Tutoriales"), completada = true },
              new Tarea { nombre = "Comprar leche", categoria = new Categoria("Compras"), completada = false }
            };
        }
    }
}
