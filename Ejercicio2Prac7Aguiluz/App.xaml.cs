using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio2Prac7Aguiluz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new contentPageDemostracion();


        }

       
    }
}