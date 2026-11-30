using Microsoft.Maui.Controls;
using SisVenda.Models;
using SisVenda.Services;

namespace SisVenda;

public partial class CategoriaFormPage : ContentPage, IQueryAttributable
{
    private Categoria? categoria;
    private string? idRota;

    public CategoriaFormPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        idRota = query.TryGetValue("id", out var id) ? id?.ToString() : null;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (categoria is not null)
            return;

        try
        {
            if (idRota is null)
            {
                categoria = new Categoria();
            }
            else
            {
                Title = "Editar categoria";
                if (int.TryParse(idRota, out var id) && id > 0)
                    categoria = await CategoriaRepository.GetByIdAsync(id);

                if (categoria is null)
                {
                    await DisplayAlertAsync("Categorias", "Categoria não encontrada.", "OK");
                    return;
                }
            }

            nomeEntry.Text = categoria.Nome;
            nomeEntry.IsEnabled = true;
            salvarButton.IsEnabled = true;
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Categorias", "Não foi possível carregar a categoria.", "OK");
        }
    }

    private async void Salvar_Clicked(object? sender, EventArgs e)
    {
        if (categoria is null || !salvarButton.IsEnabled)
            return;

        var nome = nomeEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
        {
            await DisplayAlertAsync("Validação", "Informe o nome da categoria.", "OK");
            nomeEntry.Focus();
            return;
        }

        salvarButton.IsEnabled = false;
        cancelarButton.IsEnabled = false;
        nomeEntry.IsEnabled = false;
        try
        {
            categoria.Nome = nome;
            await CategoriaRepository.SaveAsync(categoria);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Categorias", "Não foi possível concluir o salvamento.", "OK");
        }
        finally
        {
            nomeEntry.IsEnabled = true;
            cancelarButton.IsEnabled = true;
            salvarButton.IsEnabled = true;
        }
    }

    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
