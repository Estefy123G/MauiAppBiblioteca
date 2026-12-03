using Dapper;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Data
{
    /// <summary>
    /// CRUD de la tabla detalle Libros.
    /// </summary>
    public class Libros
    {
        public async Task<Libro> InsertarAsync(Libro libro)
        {
            string sql = @"INSERT INTO Libros (Titulo, Genero, Anio, Ejemplares, AutorId)
                           VALUES (@Titulo, @Genero, @Anio, @Ejemplares, @AutorId);
                           SELECT last_insert_rowid();";
            using var conexion = BaseDatos.AbrirConexion();
            libro.Id = await conexion.ExecuteScalarAsync<int>(sql, libro);
            return libro;
        }

        // Lista todos los libros con el nombre de su autor (JOIN maestro-detalle)
        public async Task<List<Libro>> LeerTodosAsync()
        {
            string sql = @"SELECT l.*, a.Nombre AS AutorNombre
                           FROM Libros l
                           INNER JOIN Autores a ON a.Id = l.AutorId
                           ORDER BY l.Titulo;";
            using var conexion = BaseDatos.AbrirConexion();
            var lista = await conexion.QueryAsync<Libro>(sql);
            return lista.AsList();
        }

        // Lista los libros (detalle) de un autor (maestro)
        public async Task<List<Libro>> LeerPorAutorAsync(int autorId)
        {
            string sql = "SELECT * FROM Libros WHERE AutorId = @AutorId ORDER BY Anio;";
            using var conexion = BaseDatos.AbrirConexion();
            var lista = await conexion.QueryAsync<Libro>(sql, new { AutorId = autorId });
            return lista.AsList();
        }

        public async Task<bool> ActualizarAsync(Libro libro)
        {
            string sql = @"UPDATE Libros
                           SET Titulo = @Titulo,
                               Genero = @Genero,
                               Anio = @Anio,
                               Ejemplares = @Ejemplares
                           WHERE Id = @Id;";
            using var conexion = BaseDatos.AbrirConexion();
            return await conexion.ExecuteAsync(sql, libro) > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            string sql = "DELETE FROM Libros WHERE Id = @Id;";
            using var conexion = BaseDatos.AbrirConexion();
            return await conexion.ExecuteAsync(sql, new { Id = id }) > 0;
        }
    }
}
