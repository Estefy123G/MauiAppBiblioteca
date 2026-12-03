using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppBiblioteca.Data
{
    /// <summary>
    /// Crea la base de datos SQLite y las tablas Autores (maestro) y Libros (detalle).
    /// </summary>
    public static class BaseDatos
    {
        private const string NombreBdd = "biblioteca.db";
        private static bool inicializada;

        public static string Ruta =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), NombreBdd);

        public static SqliteConnection AbrirConexion()
        {
            var conexion = new SqliteConnection($"Data Source={Ruta}");
            conexion.Open();
            // SQLite no valida llaves foráneas si no se activa en cada conexión
            conexion.Execute("PRAGMA foreign_keys = ON;");

            if (!inicializada)
            {
                CrearTablas(conexion);
                inicializada = true;
            }
            return conexion;
        }

        private static void CrearTablas(SqliteConnection conexion)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Autores (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Nacionalidad TEXT NOT NULL,
                    Observaciones TEXT
                );

                CREATE TABLE IF NOT EXISTS Libros (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titulo TEXT NOT NULL,
                    Genero TEXT NOT NULL,
                    Anio INTEGER NOT NULL,
                    Ejemplares INTEGER NOT NULL,
                    AutorId INTEGER NOT NULL,
                    FOREIGN KEY (AutorId) REFERENCES Autores(Id) ON DELETE CASCADE
                );";
            conexion.Execute(sql);
        }
    }
}
