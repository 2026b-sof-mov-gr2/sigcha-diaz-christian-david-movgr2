using System;
using Microsoft.Maui.Controls;
using PoliPrestamos.Services;

namespace PoliPrestamos.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnTogglePasswordTapped(object sender, TappedEventArgs e)
        {
            TxtContrasena.IsPassword = !TxtContrasena.IsPassword;
        }

        private async void OnOlvideContrasenaTapped(object sender, TappedEventArgs e)
        {
            await DisplayAlert(
                "Recuperación de acceso",
                "Usa tus credenciales institucionales EPN o contacta al administrador de laboratorio.",
                "Entendido");
        }

        private async void OnIngresarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCorreo.Text) || string.IsNullOrWhiteSpace(TxtContrasena.Text))
            {
                await DisplayAlert("Acceso requerido", "Ingresa tu correo institucional y contraseña.", "OK");
                return;
            }

            NativeFeedbackService.ShowToast("Sesión iniciada");

            Navigation.InsertPageBefore(new MainPage(), this);
            await Navigation.PopAsync();
        }
    }
}