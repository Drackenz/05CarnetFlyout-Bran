using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio05SuCarnetFlyoutBran
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new PaginaDosFlyout();
        }
    }
}