using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
namespace VistasModelo.MVVM.ViewModels
{
    public class CommandViewModel
    {
        public ICommand ClickCommand { get;  }

        public ICommand ClickCommand1 { get;  }

        public CommandViewModel()
        {
            ClickCommand = new Command(()=>
            {
                Application.Current.MainPage.DisplayAlertAsync("Tittle", "Mensaje", "Ok");
            });
            ClickCommand1 = new Command((s) => { 
                Application.Current.MainPage.DisplayAlertAsync("Tittle", s.ToString(), "OK");
            });
        }
    }
}
