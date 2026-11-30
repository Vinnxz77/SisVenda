using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using SisVenda.Models;
using SQLite;

namespace SisVenda.Services;

public static class CategoriaRepository
{
    private static readonly SemaphoreSlim Gate = new(1);
    private static SQLiteAsyncConnection? connection;
    private static bool initialized;

    public static ObservableCollection<Categoria> Categorias { get; } = new();

    public static async Task InitializeAsync()
    {
        await Gate.WaitAsync();
        try
        {
            if (initialized)
                return;

            connection ??= new SQLiteAsyncConnection(
                Path.Combine(FileSystem.AppDataDirectory, "sisvenda.db3"));
            await connection.CreateTableAsync<Categoria>();
            await LoadCoreAsync(connection);
            initialized = true;
        }
        finally
        {
            Gate.Release();
        }
    }

    public static async Task LoadAsync()
    {
        await InitializeAsync();
        await Gate.WaitAsync();
        try
        {
            await LoadCoreAsync(connection!);
        }
        finally
        {
            Gate.Release();
        }
    }

    public static async Task<Categoria?> GetByIdAsync(int id)
    {
        await InitializeAsync();
        return await connection!.FindAsync<Categoria>(id);
    }

    public static async Task SaveAsync(Categoria categoria)
    {
        var nome = categoria.Nome?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe o nome da categoria.", nameof(categoria));

        await InitializeAsync();
        await Gate.WaitAsync();
        try
        {
            var registro = new Categoria { Id = categoria.Id, Nome = nome };
            if (registro.Id == 0)
                await connection!.InsertAsync(registro);
            else if (await connection!.UpdateAsync(registro) == 0)
                throw new InvalidOperationException("Categoria não encontrada.");

            categoria.Id = registro.Id;
            categoria.Nome = nome;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                var anterior = Categorias.FirstOrDefault(item => item.Id == registro.Id);
                if (anterior is null)
                    Categorias.Add(registro);
                else
                    Categorias[Categorias.IndexOf(anterior)] = registro;
            });
        }
        finally
        {
            Gate.Release();
        }
    }

    public static async Task RemoveAsync(int id)
    {
        await InitializeAsync();
        await Gate.WaitAsync();
        try
        {
            await connection!.DeleteAsync<Categoria>(id);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                var registro = Categorias.FirstOrDefault(item => item.Id == id);
                if (registro is not null)
                    Categorias.Remove(registro);
            });
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task LoadCoreAsync(SQLiteAsyncConnection database)
    {
        var registros = await database.Table<Categoria>().OrderBy(item => item.Id).ToListAsync();
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Categorias.Clear();
            foreach (var registro in registros)
                Categorias.Add(registro);
        });
    }
}
