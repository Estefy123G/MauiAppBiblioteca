using MauiAppBiblioteca.Data;
using MauiAppBiblioteca.Models;

namespace MauiAppBiblioteca.Views;

/// <summary>
/// Página MAESTRO: lista de autores.
/// </summary>
public partial class AutoresPage : ContentPage
{
    private readonly Autores autores = new();

    public AutoresPage()
    {
        InitializeComponent();
    }

    // Se recarga la lista cada vez que se vuelve a esta página
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAutoresAsync();
    }

    private async Task CargarAutoresAsync()
    {
        try
        {
            AutoresCollectionView.ItemsSource = await autores.LeerAsync(BuscarSearchBar.Text ?? "");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo cargar la lista de autores. " + ex.Message, "OK");
        }
    }

    private async void BuscarSearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        await CargarAutoresAsync();
    }

    private async void AutoresCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Autor autor)
            return;

        // Se limpia la selección para poder volver a tocar el mismo autor
        AutoresCollectionView.SelectedItem = null;
        await Navigation.PushAsync(new AutorPage(autor));
    }

    private async void cmdVerLibros_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LibrosPage());
    }

    private async void cmdNuevoAutor_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AutorPage(null));
    }
}
