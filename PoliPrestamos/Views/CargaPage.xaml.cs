using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace PoliPrestamos.Views
{
    public partial class CargaPage : ContentPage
    {
        private bool _navegado;

        public CargaPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_navegado)
                return;

            _navegado = true;
            await Task.Delay(1800);

            Navigation.InsertPageBefore(new LoginPage(), this);
            await Navigation.PopAsync();
        }
    }
}