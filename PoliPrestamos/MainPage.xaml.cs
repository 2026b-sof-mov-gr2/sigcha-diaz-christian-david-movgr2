using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using PoliPrestamos.Models;
using PoliPrestamos.Services;
using PoliPrestamos.Views;

namespace PoliPrestamos
{
    public partial class MainPage : ContentPage
    {
        private List<Prestamo> _todosLosPrestamos = new();
        private bool _soloConCarnet;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarDesdeSqliteAsync();
        }

        private async Task CargarDesdeSqliteAsync()
        {
            try
            {
                _todosLosPrestamos = await SqlitePrestamoService.ObtenerTodosAsync();
                LblResumenUsuario.Text = $"{_todosLosPrestamos.Count} préstamos registrados en SQLite";
                FiltrarLista();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error SQLite", $"No se pudo leer la base local: {ex.Message}", "OK");
            }
        }

        private void FiltrarLista()
        {
            IEnumerable<Prestamo> resultado = _todosLosPrestamos;

            if (_soloConCarnet)
                resultado = resultado.Where(p => p.DejoCarnet);

            string texto = TxtBuscar.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(texto))
            {
                resultado = resultado.Where(p =>
                    p.Articulo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    p.Estudiante.Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            ListaPrestamos.ItemsSource = resultado.ToList();
        }

        private void OnToggleBuscarTapped(object sender, TappedEventArgs e)
        {
            BarraBusqueda.IsVisible = !BarraBusqueda.IsVisible;
            if (!BarraBusqueda.IsVisible)
            {
                TxtBuscar.Text = string.Empty;
                FiltrarLista();
            }
        }

        private void OnBuscarTextChanged(object sender, TextChangedEventArgs e)
        {
            FiltrarLista();
        }

        private void OnSoloCarnetToggled(object sender, ToggledEventArgs e)
        {
            _soloConCarnet = e.Value;
            FiltrarLista();
        }

        private async void OnRestaurarDatosClicked(object sender, EventArgs e)
        {
            await SqlitePrestamoService.RestablecerDatosDemoAsync();
            await CargarDesdeSqliteAsync();
            NativeFeedbackService.ShowToast("Datos iniciales restaurados");
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            Navigation.InsertPageBefore(new LoginPage(), this);
            await Navigation.PopAsync();
        }

        private void OnTabTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not string tab)
                return;

            VistaPrestamos.IsVisible = tab == "PRESTAMOS";
            VistaUsuario.IsVisible = tab == "USUARIO";
            VistaAjustes.IsVisible = tab == "AJUSTES";

            var activoBg = Color.FromArgb("#D2E3FC");
            var activoColor = Color.FromArgb("#0F3868");
            var inactivoColor = Color.FromArgb("#4B5563");

            PillPrestamos.BackgroundColor = tab == "PRESTAMOS" ? activoBg : Colors.Transparent;
            IconPrestamos.Fill = tab == "PRESTAMOS" ? activoColor : inactivoColor;
            LblPrestamos.TextColor = tab == "PRESTAMOS" ? activoColor : inactivoColor;
            LblPrestamos.FontAttributes = tab == "PRESTAMOS" ? FontAttributes.Bold : FontAttributes.None;

            PillUsuario.BackgroundColor = tab == "USUARIO" ? activoBg : Colors.Transparent;
            IconUsuario.Fill = tab == "USUARIO" ? activoColor : inactivoColor;
            LblUsuario.TextColor = tab == "USUARIO" ? activoColor : inactivoColor;
            LblUsuario.FontAttributes = tab == "USUARIO" ? FontAttributes.Bold : FontAttributes.None;

            PillAjustes.BackgroundColor = tab == "AJUSTES" ? activoBg : Colors.Transparent;
            IconAjustes.Fill = tab == "AJUSTES" ? activoColor : inactivoColor;
            LblAjustes.TextColor = tab == "AJUSTES" ? activoColor : inactivoColor;
            LblAjustes.FontAttributes = tab == "AJUSTES" ? FontAttributes.Bold : FontAttributes.None;
        }

        // Click en FAB -> Formulario Create
        private async void OnFabTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new FormularioPage(null));
        }

        // Click en Card -> Formulario Update
        private async void OnItemTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is Prestamo seleccionado)
            {
                await Navigation.PushAsync(new FormularioPage(seleccionado));
            }
        }

        // Click en Papelera Roja -> AlertDialog Nativo + SQLite Delete + Toast Nativo
        private async void OnEliminarTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is Prestamo prestamo)
            {
                bool confirmar = await DisplayAlert(
                    "¿Confirmar devolución?",
                    "Esta acción no se puede deshacer.",
                    "Eliminar",
                    "Cancelar");

                if (confirmar)
                {
                    await SqlitePrestamoService.EliminarAsync(prestamo);
                    await CargarDesdeSqliteAsync();
                    NativeFeedbackService.ShowToast("Devolución registrada");
                }
            }
        }
    }
}