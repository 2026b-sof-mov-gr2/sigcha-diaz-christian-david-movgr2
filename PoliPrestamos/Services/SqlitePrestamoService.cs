using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SQLite;
using PoliPrestamos.Models;

namespace PoliPrestamos.Services
{
    public static class SqlitePrestamoService
    {
        private static SQLiteAsyncConnection? _db;

        private const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache;

        private static async Task InitAsync()
        {
            if (_db != null)
                return;

            string rutaDb = Path.Combine(FileSystem.AppDataDirectory, "poliprestamos.db3");
            _db = new SQLiteAsyncConnection(rutaDb, Flags);
            await _db.CreateTableAsync<Prestamo>();

            int total = await _db.Table<Prestamo>().CountAsync();
            if (total == 0)
            {
                await _db.InsertAllAsync(new[]
                {
                    new Prestamo
                    {
                        Articulo = "Zapatilla / Regleta",
                        Estudiante = "Ana Gómez",
                        FechaDevolucion = new DateTime(2026, 12, 17),
                        DejoCarnet = true,
                        Observaciones = "6 tomas con protector",
                        Icono = "REGLETA"
                    },
                    new Prestamo
                    {
                        Articulo = "Cable HDMI 3m",
                        Estudiante = "Luis Pérez",
                        FechaDevolucion = new DateTime(2026, 10, 9),
                        DejoCarnet = true,
                        Observaciones = "Para exposición en laboratorio",
                        Icono = "HDMI"
                    },
                    new Prestamo
                    {
                        Articulo = "Llave Casillero 4A",
                        Estudiante = "Sofía Torres",
                        FechaDevolucion = new DateTime(2026, 10, 7),
                        DejoCarnet = false,
                        Observaciones = "Casillero piso 2",
                        Icono = "LLAVE"
                    }
                });
            }
        }

        public static async Task<List<Prestamo>> ObtenerTodosAsync()
        {
            await InitAsync();
            return await _db!.Table<Prestamo>().ToListAsync();
        }

        public static async Task AgregarAsync(Prestamo nuevo)
        {
            await InitAsync();
            await _db!.InsertAsync(nuevo);
        }

        public static async Task ActualizarAsync(Prestamo editado)
        {
            await InitAsync();
            await _db!.UpdateAsync(editado);
        }

        public static async Task EliminarAsync(Prestamo item)
        {
            await InitAsync();
            await _db!.DeleteAsync(item);
        }

        public static async Task RestablecerDatosDemoAsync()
        {
            await InitAsync();
            await _db!.DeleteAllAsync<Prestamo>();
            _db = null;
            await InitAsync();
        }
    }
}