using Dapper;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Data
{
    /// <summary>
    /// CRUD de la tabla maestro Autores.
    /// </summary>
    public class Autores
    {
        public async Task<Autor> InsertarAsync(Autor autor)
        {
            string sql = @"INSERT INTO Autores (Nombre, Nacionalidad, Observaciones)
                           VALUES (@Nombre, @Nacionalidad, @Observaciones);
                           SELECT last_insert_rowid();";
            using var conexion = BaseDatos.AbrirConexion();
            autor.Id = await conexion.ExecuteScalarAsync<int>(sql, autor);
            return autor;
        }

        public async Task<List<Autor>> LeerAsync(string filtro = "")
        {
            string sql = @"SELECT a.Id, a.Nombre, a.Nacionalidad, a.Observaciones,
                                  (SELECT COUNT(*) FROM Libros l WHERE l.AutorId = a.Id) AS TotalLibros
                           FROM Autores a
                           WHERE a.Nombre LIKE @Filtro
                           ORDER BY a.Nombre;";
            using var conexion = BaseDatos.AbrirConexion();
            var lista = await conexion.QueryAsync<Autor>(sql, new { Filtro = $"%{filtro}%" });
            return lista.AsList();
        }

        public async Task<Autor?> LeerPorIdAsync(int id)
        {
            string sql = "SELECT * FROM Autores WHERE Id = @Id;";
            using var conexion = BaseDatos.AbrirConexion();
            return await conexion.QueryFirstOrDefaultAsync<Autor>(sql, new { Id = id });
        }

        public async Task<bool> ActualizarAsync(Autor autor)
        {
            string sql = @"UPDATE Autores
                           SET Nombre = @Nombre,
                               Nacionalidad = @Nacionalidad,
                               Observaciones = @Observaciones
                           WHERE Id = @Id;";
            using var conexion = BaseDatos.AbrirConexion();
            return await conexion.ExecuteAsync(sql, autor) > 0;
        }

        // Al eliminar un autor se eliminan también sus libros (ON DELETE CASCADE)
        public async Task<bool> EliminarAsync(int id)
        {
            string sql = "DELETE FROM Autores WHERE Id = @Id;";
            using var conexion = BaseDatos.AbrirConexion();
            return await conexion.ExecuteAsync(sql, new { Id = id }) > 0;
        }
    }
}
