using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio1_6376115
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new Suma();
        }

       
    }
}