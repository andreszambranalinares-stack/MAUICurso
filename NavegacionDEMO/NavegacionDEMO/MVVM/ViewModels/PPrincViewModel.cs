using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using NavegacionDEMO.MVVM.Models;
namespace NavegacionDEMO.MVVM.ViewModels
{
    public class PPrincViewModel
    {
        public ObservableCollection<Categoria> Categorias { get; set; }
        public PPrincViewModel()
        {
            Categorias = new ObservableCollection<Categoria>
            {
                new Categoria { IDCategoria = 1, NombreCategoria = "Trabajo" },
                new Categoria { IDCategoria = 2, NombreCategoria = "Casa" },
                new Categoria { IDCategoria = 3, NombreCategoria = "Educación" }
            };
        }

    }
}
