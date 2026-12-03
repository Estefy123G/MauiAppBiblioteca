namespace MauiAppBiblioteca.Models
{
    // Tabla DETALLE (relacionada con Autor mediante AutorId)
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Ejemplares { get; set; }
        public int AutorId { get; set; }

        // Campo de consulta (JOIN con Autores), no es columna de la tabla
        public string AutorNombre { get; set; } = string.Empty;
    }
}
