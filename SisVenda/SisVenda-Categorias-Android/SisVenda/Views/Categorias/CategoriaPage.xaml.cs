using Microsoft.Maui.Controls;
using SisVenda.Services;

namespace SisVenda;

public partial class CategoriaPage : ContentPage
{
    public CategoriaPage()
    {
        InitializeComponent();
        categoriasCollectionView.ItemsSource = CategoriaRepository.Categorias;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await CategoriaRepository.InitializeAsync();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Categorias", "Não foi possível carregar as categorias.", "OK");
        }
    }

    private async void Novo_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CategoriaFormPage));
    }

    private async void Editar_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: int id })
            await Shell.Current.GoToAsync($"{nameof(CategoriaFormPage)}?id={id}");
    }

    private async void Excluir_Clicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: int id, IsEnabled: true } botao)
            return;

        botao.IsEnabled = false;
        try
        {
            var categoria = await CategoriaRepository.GetByIdAsync(id);
            if (categoria is null)
                return;

            var confirmar = await DisplayAlertAsync("Confirmar exclusão",
                $"Excluir a categoria \"{categoria.Nome}\"?", "Excluir", "Cancelar");
            if (confirmar)
                await CategoriaRepository.RemoveAsync(id);
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Categorias", "Não foi possível excluir a categoria.", "OK");
        }
        finally
        {
            botao.IsEnabled = true;
        }
    }
}
