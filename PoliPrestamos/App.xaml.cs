using Microsoft.Maui;
using Microsoft.Maui.Controls;
using PoliPrestamos.Views;

namespace PoliPrestamos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new CargaPage()));
        }
    }
}