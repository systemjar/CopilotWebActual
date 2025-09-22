using Application.Common.Models;
using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Web.Components.Common;
using Web.Components.Pages;

public partial class EmpresasBase : ComponentBase, IDisposable
{
    [Inject] protected IEmpresaService EmpresaService { get; set; } = default!;
    [Inject] protected NavigationManager Navigation { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected IDialogService DialogService { get; set; } = default!;

    protected List<EmpresaDetalleDto> _empresas = new();
    protected MudTable<EmpresaDetalleDto>? _tablaEmpresas;
    private CancellationTokenSource _cts = new();
    private bool _disposed;
    protected FiltroTabla _filtro = new(); // Modelo genérico de filtro

    protected bool FiltroActivo =>
    !string.IsNullOrWhiteSpace(_filtro.Texto) || _filtro.Estado is not null;

    protected override void OnInitialized()
    {
        _disposed = false;
    }

    public void Dispose()
    {
        _disposed = true;
        _cts.Cancel();
        _cts.Dispose();
    }

    protected async Task<TableData<EmpresaDetalleDto>> LoadEmpresas(TableState state, CancellationToken cancellationToken)
    {
        try
        {
            var linkedToken = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken).Token;

            Console.WriteLine($"[Componente] Recibido Page: {state.Page}, PageSize: {state.PageSize}");

            var response = await EmpresaService.GetEmpresasAsync(state.Page, state.PageSize, _filtro, linkedToken);

            if (!response.IsSuccess || linkedToken.IsCancellationRequested)
            {
                return new TableData<EmpresaDetalleDto> { TotalItems = 0, Items = new List<EmpresaDetalleDto>() };
            }

            Console.WriteLine($"[Componente] TotalItems: {response.TotalCount}, Devueltos: {response.Result!.Count}");

            return new TableData<EmpresaDetalleDto>
            {
                TotalItems = response.TotalCount,
                Items = response.Result!
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en LoadEmpresas: {ex.Message}");
            return new TableData<EmpresaDetalleDto> { TotalItems = 0, Items = new List<EmpresaDetalleDto>() };
        }
    }

    protected void NuevaEmpresa() => Navigation.NavigateTo("/empresas/nueva");

    protected void EditarEmpresa(EmpresaDetalleDto empresa) => Navigation.NavigateTo($"/empresas/editar/{empresa.Id}");

    protected async Task AplicarFiltro()
    {
        if (_tablaEmpresas is not null)
            await _tablaEmpresas.ReloadServerData();
    }

    protected async Task ConfirmarEliminacion(Guid id)
    {
        var parameters = new DialogParameters
            {
                { "ContentText", "¿Estás seguro que deseas eliminar esta empresa?" },
                { "ButtonText", "Eliminar" },
                { "Color", Color.Error }
            };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Confirmar eliminación", parameters, options);
        var result = await dialog.Result;

        if (result != null && result.Data is bool confirm && confirm)
        {
            var response = await EmpresaService.DeleteEmpresaAsync(id);
            if (response.IsSuccess)
            {
                if (!_disposed)
                {
                    Snackbar.Add("Empresa eliminada correctamente", Severity.Success);
                    if (_tablaEmpresas is not null)
                    {
                        await _tablaEmpresas.ReloadServerData();
                    }
                }
            }
            else
            {
                if (!_disposed)
                    Snackbar.Add($"Error: {response.ErrorMessage}", Severity.Error);
            }
        }
    }

    protected async Task QuitarFiltro()
    {
        _filtro.Texto = string.Empty;
        _filtro.Estado = null;

        if (_tablaEmpresas is not null)
            await _tablaEmpresas.ReloadServerData();
    }
}