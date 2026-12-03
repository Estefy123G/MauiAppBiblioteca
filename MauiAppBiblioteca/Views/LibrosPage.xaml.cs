using MauiAppBiblioteca.Data;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Views;

/// <summary>
/// Lista general de libros de todos los autores.
/// </summary>
public partial class LibrosPage : ContentPage
{
    private readonly Libros libros = new();
    private readonly Autores autores = new();

    public LibrosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            LibrosCollectionView.ItemsSource = await libros.LeerTodosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudieron cargar los libros. " + ex.Message, "OK");
        }
    }

    private async void LibrosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Libro libro)
            return;

        LibrosCollectionView.SelectedItem = null;
        var autor = await autores.LeerPorIdAsync(libro.AutorId);
        if (autor != null)
            await Navigation.PushAsync(new LibroPage(autor, libro));
    }

    private async void cmdVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
