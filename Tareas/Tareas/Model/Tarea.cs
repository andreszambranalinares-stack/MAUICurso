using System;
using System.Collections.Generic;
using System.Text;


namespace Tareas.Model
{
    public class Tarea
    {
        public int idTarea { get; set; }
        public string nombre { get; set; }
        public Categoria categoria { get; set; }
        public bool completada { get; set; }


    }
}
