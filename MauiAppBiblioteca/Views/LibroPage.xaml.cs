using MauiAppBiblioteca.Data;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Views;

/// <summary>
/// Página DETALLE: crear, actualizar y eliminar un libro de un autor.
/// </summary>
public partial class LibroPage : ContentPage
{
    private static readonly List<string> Generos = new()
    {
        "Novela", "Cuento", "Poesía", "Ensayo", "Ciencia ficción", "Fantasía", "Historia", "Técnico"
    };

    private readonly Libros libros = new();
    private readonly Autor autor;
    private readonly Libro? libro;

    public LibroPage(Autor autorDelLibro, Libro? libroSeleccionado)
    {
        InitializeComponent();
        autor = autorDelLibro;
        libro = libroSeleccionado;

        GeneroPicker.ItemsSource = Generos;
        AutorLabel.Text = $"Autor: {autor.Nombre}";
        AutorIdEntry.Text = autor.Id.ToString();

        if (libro != null)
        {
            // modo edición
            Title = "Editar libro";
            TituloLabel.Text = "Editar libro";
            IdEntry.Text = libro.Id.ToString();
            TituloEntry.Text = libro.Titulo;
            GeneroPicker.SelectedItem = Generos.Contains(libro.Genero) ? libro.Genero : null;
            AnioEntry.Text = libro.Anio.ToString();
            EjemplaresEntry.Text = libro.Ejemplares.ToString();
            cmdEliminar.IsVisible = true;
        }
        else
        {
            // modo creación
            Title = "Nuevo libro";
        }
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        string titulo = TituloEntry.Text?.Trim() ?? "";
        string? genero = GeneroPicker.SelectedItem as string;

        if (string.IsNullOrEmpty(titulo) || genero == null)
        {
            await DisplayAlertAsync("Validación", "Ingrese el título y seleccione un género.", "OK");
            return;
        }
        if (!int.TryParse(AnioEntry.Text, out int anio) || anio < 1000 || anio > DateTime.Now.Year)
        {
            await DisplayAlertAsync("Validación", $"Ingrese un año válido (1000 - {DateTime.Now.Year}).", "OK");
            return;
        }
        if (!int.TryParse(EjemplaresEntry.Text, out int ejemplares) || ejemplares < 0)
        {
            await DisplayAlertAsync("Validación", "Ingrese un número de ejemplares válido (0 o más).", "OK");
            return;
        }

        try
        {
            var datos = new Libro
            {
                Id = libro?.Id ?? 0,
                Titulo = titulo,
                Genero = genero,
                Anio = anio,
                Ejemplares = ejemplares,
                AutorId = autor.Id
            };

            if (libro == null)
            {
                await libros.InsertarAsync(datos);
                await DisplayAlertAsync("Éxito", "Libro registrado con éxito.", "OK");
            }
            else
            {
                bool actualizado = await libros.ActualizarAsync(datos);
                await DisplayAlertAsync(actualizado ? "Éxito" : "Información",
                    actualizado ? "Libro actualizado con éxito." : "No se pudo actualizar el libro.", "OK");
            }
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar el libro. " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        if (libro == null) return;

        bool confirmar = await DisplayAlertAsync("Confirmar",
            $"¿Eliminar el libro '{libro.Titulo}'?", "Sí, eliminar", "Cancelar");
        if (!confirmar) return;

        try
        {
            if (await libros.EliminarAsync(libro.Id))
            {
                await DisplayAlertAsync("Éxito", "Libro eliminado con éxito.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar el libro.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar el libro. " + ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
