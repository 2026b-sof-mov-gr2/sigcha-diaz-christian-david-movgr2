using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using PoliPrestamos.Models;
using PoliPrestamos.Services;

namespace PoliPrestamos.Views
{
    public partial class FormularioPage : ContentPage
    {
        private readonly Prestamo? _prestamoExistente;
        private DateTime _fechaActual;
        private string _iconoSeleccionado = "REGLETA";

        public FormularioPage(Prestamo? prestamoAEditar = null)
        {
            InitializeComponent();
            _prestamoExistente = prestamoAEditar;

            if (_prestamoExistente != null)
            {
                LblCabecera.Text = "Solicitud";
                BtnGuardar.Text = "Actualizar";
                TxtArticulo.Text = _prestamoExistente.Articulo;
                TxtEstudiante.Text = _prestamoExistente.Estudiante;
                _fechaActual = _prestamoExistente.FechaDevolucion;
                SwCarnet.IsToggled = _prestamoExistente.DejoCarnet;
                _iconoSeleccionado = NormalizarIcono(_prestamoExistente.Icono);
            }
            else
            {
                LblCabecera.Text = "Solicitud";
                BtnGuardar.Text = "Guardar";
                _fechaActual = DateTime.Today;
                SwCarnet.IsToggled = true;
                _iconoSeleccionado = "REGLETA";
            }

            DpFecha.Date = _fechaActual;
            ActualizarChipsIcono();
            RenderizarCalendario(_fechaActual);
        }

        private void OnDatePickerSelected(object? sender, DateChangedEventArgs e)
        {
            _fechaActual = e.NewDate;
            RenderizarCalendario(_fechaActual);
        }

        private void RenderizarCalendario(DateTime fecha)
        {
            GridDiasCalendario.Children.Clear();

            var primerDiaMes = new DateTime(fecha.Year, fecha.Month, 1);
            int diasEnMes = DateTime.DaysInMonth(fecha.Year, fecha.Month);

            // Lunes = 0 ... Domingo = 6
            int offset = ((int)primerDiaMes.DayOfWeek + 6) % 7;

            for (int dia = 1; dia <= diasEnMes; dia++)
            {
                int posicion = offset + dia - 1;
                int fila = posicion / 7;
                int columna = posicion % 7;

                if (fila >= 5)
                    break;

                bool esSeleccionado = dia == fecha.Day;
                int diaCapturado = dia;

                var celda = new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = 15 },
                    StrokeThickness = 0,
                    BackgroundColor = esSeleccionado ? Color.FromArgb("#0F3868") : Colors.Transparent,
                    WidthRequest = 30,
                    HeightRequest = 30,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };

                var tap = new TapGestureRecognizer();
                tap.Tapped += (_, _) =>
                {
                    _fechaActual = new DateTime(fecha.Year, fecha.Month, diaCapturado);
                    DpFecha.Date = _fechaActual;
                    RenderizarCalendario(_fechaActual);
                };
                celda.GestureRecognizers.Add(tap);

                celda.Content = new Label
                {
                    Text = dia.ToString(),
                    FontSize = 12,
                    FontAttributes = esSeleccionado ? FontAttributes.Bold : FontAttributes.None,
                    TextColor = esSeleccionado ? Colors.White : Color.FromArgb("#1F2937"),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };

                GridDiasCalendario.Add(celda, columna, fila);
            }
        }

        private void OnIconoTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is string icon)
            {
                _iconoSeleccionado = icon;
                ActualizarChipsIcono();
            }
        }

        private void ActualizarChipsIcono()
        {
            EstilizarChip(ChipRegleta, LblChipRegleta, _iconoSeleccionado == "REGLETA");
            EstilizarChip(ChipHdmi, LblChipHdmi, _iconoSeleccionado == "HDMI");
            EstilizarChip(ChipLlave, LblChipLlave, _iconoSeleccionado == "LLAVE");
            EstilizarChip(ChipOtro, LblChipOtro, _iconoSeleccionado == "OTRO");
        }

        private static void EstilizarChip(Border chip, Label label, bool activo)
        {
            chip.BackgroundColor = activo ? Color.FromArgb("#0F3868") : Color.FromArgb("#F1F4F9");
            chip.Stroke = activo ? Color.FromArgb("#0F3868") : Color.FromArgb("#CBD5E1");
            label.TextColor = activo ? Colors.White : Color.FromArgb("#374151");
        }

        private static string NormalizarIcono(string icono) => icono switch
        {
            "REGLETA" or "ELECTRICO" or "🔌" => "REGLETA",
            "HDMI" or "VIDEO" or "🖥️" => "HDMI",
            "LLAVE" or "🔑" => "LLAVE",
            _ => "OTRO"
        };

        private async void OnVolverTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtArticulo.Text) || string.IsNullOrWhiteSpace(TxtEstudiante.Text))
            {
                await DisplayAlert("Campos incompletos", "Por favor ingresa el nombre del artículo y del estudiante.", "OK");
                return;
            }

            if (_prestamoExistente == null)
            {
                await SqlitePrestamoService.AgregarAsync(new Prestamo
                {
                    Articulo = TxtArticulo.Text.Trim(),
                    Estudiante = TxtEstudiante.Text.Trim(),
                    FechaDevolucion = _fechaActual,
                    DejoCarnet = SwCarnet.IsToggled,
                    Icono = _iconoSeleccionado
                });

                NativeFeedbackService.ShowToast("Préstamo registrado");
            }
            else
            {
                await SqlitePrestamoService.ActualizarAsync(new Prestamo
                {
                    Id = _prestamoExistente.Id,
                    Articulo = TxtArticulo.Text.Trim(),
                    Estudiante = TxtEstudiante.Text.Trim(),
                    FechaDevolucion = _fechaActual,
                    DejoCarnet = SwCarnet.IsToggled,
                    Icono = _iconoSeleccionado
                });

                NativeFeedbackService.ShowToast("Préstamo actualizado");
            }

            await Navigation.PopAsync();
        }
    }
}