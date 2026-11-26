using System;
using System.Collections.Generic;
using System.Text;
using PropertyChanged;

namespace Ahorcado.Models
{
    [AddINotifyPropertyChangedInterface]
    internal class Ahorcado
    {
        public string palabraSecreta { get; set; }
        public int numeroErrores { get; set; }
        public string palabraAcertar { get; set; }
        public string ImagenAhorcado { get; set; }


        public string PalabraGuiones { get; set; }

        public string[] letras { get; set; } ={

    "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
    "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S",
    "T", "U", "V", "W", "X", "Y", "Z"
     };
    }
}
