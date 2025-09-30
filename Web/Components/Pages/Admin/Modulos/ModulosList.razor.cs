using Application.DTOs.Access.Modulos;
using Businnes.Services.Access;
using Domain.Entities.User;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MudBlazor;
using Web.Components.Common;
using Web.Components.Common.Grids;

public partial class ModulosListBase : ComponentBase, IDisposable
{
    public GridComponentBase<Modulo, ModuloDto>? _gridModulos;
    private CancellationTokenSource _cts = new();
    private bool _disposed;

    protected override void OnInitialized() => _disposed = false;

    public void Dispose()
    {
        _disposed = true;
        _cts.Cancel();
        _cts.Dispose();
    }

    protected void NuevoModulo() => Navigation.NavigateTo("/modulos/nuevo");

    protected void EditarModulo(ModuloDto modulo) => Navigation.NavigateTo($"/modulos/editar/{modulo.Id}");

    protected async Task ConfirmarEliminacion(Guid id)
    {
        var parameters = new DialogParameters
        {
            { "ContentText", "¿Estás seguro que deseas eliminar este módulo?" },
            { "ButtonText", "Eliminar" },
            { "Color", Color.Error }
        };

        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Confirmar eliminación", parameters);
        var result = await dialog.Result;

        if (result?.Data is bool confirm && confirm)
        {
            var response = await ModuloService.DeleteModuloAsync(id);
            if (response.IsSuccess && !_disposed)
            {
                Snackbar.Add("Módulo eliminado correctamente", Severity.Success);
                if (_gridModulos is not null)
                    await _gridModulos.Recargar();
            }
            else if (!_disposed)
            {
                Snackbar.Add($"Error: {response.ErrorMessage}", Severity.Error);
            }
        }
    }
}