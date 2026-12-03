using MauiAppBiblioteca.Data;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Views;

/// <summary>
/// Página MAESTRO-DETALLE: datos del autor (crear, actualizar, eliminar)
/// y la lista de sus libros.
/// </summary>
public partial class AutorPage : ContentPage
{
    private readonly Autores autores = new();
    private readonly Libros libros = new();
    private Autor? autor;

    public AutorPage(Autor? autorSeleccionado)
    {
        InitializeComponent();
        autor = autorSeleccionado;
        CargarCampos();
        ActualizarEstado();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RecargarAutorAsync();
        await CargarLibrosAsync();
    }

    // Muestra en el formulario los datos del autor (modo edición)
    private void CargarCampos()
    {
        if (autor == null || autor.Id == 0) return;
        IdEntry.Text = autor.Id.ToString();
        NombreEntry.Text = autor.Nombre;
        NacionalidadEntry.Text = autor.Nacionalidad;
        ObservacionesEntry.Text = autor.Observaciones;
    }

    // Vuelve a leer el autor desde la base de datos para mostrar sus datos actualizados
    private async Task RecargarAutorAsync()
    {
        if (autor == null || autor.Id == 0) return;
        try
        {
            var desdeBdd = await autores.LeerPorIdAsync(autor.Id);
            if (desdeBdd != null)
            {
                autor = desdeBdd;
                CargarCampos();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo leer el autor. " + ex.Message, "OK");
        }
    }

    private void ActualizarEstado()
    {
        bool existe = autor != null && autor.Id > 0;
        Title = existe ? "Editar autor" : "Nuevo autor";
        TituloLabel.Text = existe ? autor!.Nombre : "Nuevo autor";
        cmdEliminar.IsEnabled = existe;
        cmdNuevoLibro.IsEnabled = existe;
        SinLibrosLabel.Text = existe
            ? "Este autor aún no tiene libros. Pulse 'Agregar libro'."
            : "Guarde el autor para poder registrar sus libros.";
    }

    private async Task CargarLibrosAsync()
    {
        if (autor == null || autor.Id == 0)
        {
            LibrosCollectionView.ItemsSource = null;
            return;
        }
        try
        {
            var lista = await libros.LeerPorAutorAsync(autor.Id);
            LibrosCollectionView.ItemsSource = lista;
            LibrosLabel.Text = $"Libros del autor ({lista.Count})";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudieron cargar los libros. " + ex.Message, "OK");
        }
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        string nombre = NombreEntry.Text?.Trim() ?? "";
        string nacionalidad = NacionalidadEntry.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(nacionalidad))
        {
            await DisplayAlertAsync("Validación", "El nombre y la nacionalidad son obligatorios.", "OK");
            return;
        }

        try
        {
            bool esNuevo = autor == null || autor.Id == 0;
            autor ??= new Autor();
            autor.Nombre = nombre;
            autor.Nacionalidad = nacionalidad;
            autor.Observaciones = ObservacionesEntry.Text?.Trim() ?? "";

            if (esNuevo)
            {
                await autores.InsertarAsync(autor);
                await DisplayAlertAsync("Éxito", "Autor creado con éxito. Ahora puede agregar sus libros.", "OK");
            }
            else
            {
                bool actualizado = await autores.ActualizarAsync(autor);
                await DisplayAlertAsync(actualizado ? "Éxito" : "Información",
                    actualizado ? "Autor actualizado con éxito." : "No se pudo actualizar el autor.", "OK");
            }
            CargarCampos();
            ActualizarEstado();
            await CargarLibrosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar el autor. " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        if (autor == null || autor.Id == 0) return;

        bool confirmar = await DisplayAlertAsync("Confirmar",
            $"¿Eliminar a '{autor.Nombre}'? También se eliminarán todos sus libros.", "Sí, eliminar", "Cancelar");
        if (!confirmar) return;

        try
        {
            if (await autores.EliminarAsync(autor.Id))
            {
                await DisplayAlertAsync("Éxito", "Autor eliminado con éxito.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar el autor.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar el autor. " + ex.Message, "OK");
        }
    }

    private async void LibrosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Libro libro || autor == null)
            return;

        LibrosCollectionView.SelectedItem = null;
        await Navigation.PushAsync(new LibroPage(autor, libro));
    }

    private async void cmdVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void cmdNuevoLibro_Clicked(object sender, EventArgs e)
    {
        if (autor == null || autor.Id == 0) return;
        await Navigation.PushAsync(new LibroPage(autor, null));
    }
}
