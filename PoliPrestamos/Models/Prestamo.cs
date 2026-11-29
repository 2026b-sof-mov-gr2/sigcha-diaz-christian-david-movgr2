using System;
using Microsoft.Maui.Controls.Shapes;
using SQLite;

namespace PoliPrestamos.Models
{
    public class Prestamo
    {
        private static readonly PathGeometryConverter GeometryConverter = new();

        [PrimaryKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Articulo { get; set; } = string.Empty;
        public string Estudiante { get; set; } = string.Empty;
        public DateTime FechaDevolucion { get; set; } = DateTime.Today;
        public bool DejoCarnet { get; set; } = true;
        public string Observaciones { get; set; } = string.Empty;
        public string Icono { get; set; } = "REGLETA";

        [Ignore]
        public string TextoEstudiante => $"Estudiante: {Estudiante}";

        [Ignore]
        public string TextoDevolucion => $"Devolución: {FechaDevolucion:dd/MM/yy}";

        [Ignore]
        public Geometry? IconoGeometry =>
            GeometryConverter.ConvertFromInvariantString(PathDataIcono) as Geometry;

        [Ignore]
        public string PathDataIcono => Icono switch
        {
            // Zapatilla / Regleta inclinada con tomas
            "REGLETA" or "ELECTRICO" or "🔌" =>
                "F0 M 7 2 L 21 16 L 16 21 L 2 7 Z M 6.5 6.5 L 8.5 6.5 L 8.5 8.5 L 6.5 8.5 Z M 10.5 10.5 L 12.5 10.5 L 12.5 12.5 L 10.5 12.5 Z M 14.5 14.5 L 16.5 14.5 L 16.5 16.5 L 14.5 16.5 Z M 18.5 18.5 L 22.5 22.5 L 21.2 23.8 L 17.2 19.8 Z",
 
            // Cable HDMI en U con dos conectores arriba
            "HDMI" or "VIDEO" or "🖥️" =>
                "M 5 1 H 9 V 3 H 5 Z M 15 1 H 19 V 3 H 15 Z M 4 3 H 10 V 8 H 8.5 V 13 C 8.5 15.5 10 17 12 17 C 14 17 15.5 15.5 15.5 13 V 8 H 14 V 3 H 20 V 8 H 18.5 V 13 C 18.5 17.2 15.8 20 12 20 C 8.2 20 5.5 17.2 5.5 13 V 8 H 4 Z",

            // Llave vertical de casillero
            "LLAVE" or "🔑" =>
                "F0 M 12 2 C 8.5 2 6 4.5 6 8 C 6 10.8 7.8 13.1 10.2 13.8 V 22 H 13.8 V 20 H 16.5 V 18 H 13.8 V 16 H 16.5 V 14 H 13.8 V 13.8 C 16.2 13.1 18 10.8 18 8 C 18 4.5 15.5 2 12 2 Z M 12 5.5 C 13.4 5.5 14.5 6.6 14.5 8 C 14.5 9.4 13.4 10.5 12 10.5 C 10.6 10.5 9.5 9.4 9.5 8 C 9.5 6.6 10.6 5.5 12 5.5 Z",

            // Control / Periférico
            "CONTROL" or "PERIFERICO" or "🎮" =>
                "F0 M 4 6 H 20 C 21.7 6 23 7.3 23 9 V 16 C 23 17.7 21.7 19 20 19 H 17 L 14.5 16 H 9.5 L 7 19 H 4 C 2.3 19 1 17.7 1 16 V 9 C 1 7.3 2.3 6 4 6 Z M 6 9 V 11 H 4 V 13 H 6 V 15 H 8 V 13 H 10 V 11 H 8 V 9 H 6 Z M 16 10 H 18 V 12 H 16 Z M 18 12 H 20 V 14 H 18 Z",

            // Caja / Otro equipo
            _ =>
                "M 9 3 H 15 C 16.1 3 17 3.9 17 5 V 7 H 20 C 21.1 7 22 7.9 22 9 V 19 C 22 20.1 21.1 21 20 21 H 4 C 2.9 21 2 20.1 2 19 V 9 C 2 7.9 2.9 7 4 7 H 7 V 5 C 7 3.9 7.9 3 9 3 Z M 9 5 V 7 H 15 V 5 H 9 Z M 4 9 V 19 H 20 V 9 H 4 Z"
        };
    }
}