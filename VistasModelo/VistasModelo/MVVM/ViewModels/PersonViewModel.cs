using System;
using System.Collections.Generic;
using System.Text;
using VistasModelo.MVVM.Model;


namespace VistasModelo.MVVM.ViewModels
{
    internal class PersonViewModel
    {
        public Person person { get; set; }
        public PersonViewModel()
        {
            person = new Person
            {
                Name = "Ruben"
            };
        }    
    }
}
