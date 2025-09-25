using Application.Common.Models;
using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Interfaces;
using System.Threading.Tasks;
using Web.Components.Common;
using Web.Components.Pages;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public partial class EmpresasBase : ComponentBase, IDisposable
{
    [Inject] protected IEmpresaService EmpresaService { get; set; } = default!;
    [Inject] protected NavigationManager Navigation { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected IDialogService DialogService { get; set; } = default!;

    protected List<EmpresaDetalleDto> _empresas = new();
    protected MudDataGrid<EmpresaDetalleDto>? _tablaEmpresas;
    private CancellationTokenSource _cts = new();
    private bool _disposed;

    protected DataGridFilterMode _filterMode = DataGridFilterMode.Simple;
    protected DataGridFilterCaseSensitivity _caseSensitivity = DataGridFilterCaseSensitivity.CaseInsensitive;

    //protected bool FiltroActivo =>
    //!string.IsNullOrWhiteSpace(_filtro.Texto) || _filtro.Estado is not null;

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

    protected async Task<GridData<EmpresaDetalleDto>> LoadEmpresas(GridState<EmpresaDetalleDto> state)
    {
        // Cancelar cualquier petición anterior
        _cts.Cancel();
        _cts.Dispose();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        var _filtro = new FiltroTabla();

        Dictionary<string, string?> filtros = state.FilterDefinitions?
        .Where(f => f.Column?.PropertyName != null && !string.IsNullOrWhiteSpace(f.Value?.ToString()))
        .ToDictionary(
            f => f.Column!.PropertyName!,    // seguro porque lo filtramos arriba
            f => f.Value?.ToString()         // string? => coincide con Dictionary<string,string?>
        ) ?? new Dictionary<string, string?>();

        // Ejemplo: obtener directamente valores específicos
        filtros.TryGetValue(nameof(EmpresaDetalleDto.NumeroNit), out var nitFilter);
        filtros.TryGetValue(nameof(EmpresaDetalleDto.NombreEmpresa), out var nombreFilter);

        _filtro.Texto = nitFilter;
        try
        {
            var response = await EmpresaService.GetEmpresasAsync(state.Page, state.PageSize, _filtro, token);

            if (!response.IsSuccess || token.IsCancellationRequested)
            {
                return new GridData<EmpresaDetalleDto>
                {
                    TotalItems = 0,
                    Items = new List<EmpresaDetalleDto>()
                };
            }

            return new GridData<EmpresaDetalleDto>
            {
                TotalItems = response.TotalCount,
                Items = response.Result!
            };
        }
        catch
        {
            return new GridData<EmpresaDetalleDto>
            {
                TotalItems = 0,
                Items = new List<EmpresaDetalleDto>()
            };
        }
    }

    protected void NuevaEmpresa() => Navigation.NavigateTo("/empresas/nueva");

    protected void EditarEmpresa(EmpresaDetalleDto empresa) => Navigation.NavigateTo($"/empresas/editar/{empresa.Id}");

    //protected async Task AplicarFiltro()
    //{
    //    if (_tablaEmpresas is not null)
    //        await _tablaEmpresas.ReloadServerData();
    //}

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

    //    protected async Task QuitarFiltro()
    //    {
    //        _filtro.Texto = string.Empty;
    //        _filtro.Estado = null;

    //        if (_tablaEmpresas is not null)
    //            await _tablaEmpresas.ReloadServerData();
    //    }
}