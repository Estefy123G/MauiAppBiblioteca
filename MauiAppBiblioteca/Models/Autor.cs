namespace MauiAppBiblioteca.Models
{
    // Tabla MAESTRO
    public class Autor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;

        // Campo calculado (no es columna): cantidad de libros del autor
        public int TotalLibros { get; set; }
    }
}
