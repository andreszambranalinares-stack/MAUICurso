using System;
using System.Collections.Generic;
using System.Text;

namespace Tareas.Model
{
    public class Categoria
    {
        public string Nombre { get; set; }
        public Categoria(string nombre)
        {
            Nombre = nombre;
        }
    }
}
