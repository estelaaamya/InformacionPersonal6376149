using Microsoft.Extensions.DependencyInjection;

namespace InformacionPersonal6376149
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainPage(); // Arranca directo en la página principal
        }
    }
}