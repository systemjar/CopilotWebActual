using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Microsoft.AspNetCore.Components;
using MudBlazor;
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
            var linkedToken = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _cts.Token).Token;

            var response = await EmpresaService.GetEmpresasAsync(linkedToken); // ? Asegúrate que tu servicio acepte el token
            if (linkedToken.IsCancellationRequested || !response.IsSuccess)
            {
                return new TableData<EmpresaDetalleDto> { TotalItems = 0, Items = new List<EmpresaDetalleDto>() };
            }

            var data = response.Result!;
            var paged = data
                .Skip(state.Page * state.PageSize)
                .Take(state.PageSize)
                .ToList();

            return new TableData<EmpresaDetalleDto>
            {
                TotalItems = data.Count,
                Items = paged
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en LoadEmpresas: {ex.Message}");
            return new TableData<EmpresaDetalleDto>
            {
                TotalItems = 0,
                Items = new List<EmpresaDetalleDto>()
            };
        }
    }

    protected void NuevaEmpresa() => Navigation.NavigateTo("/empresas/nueva");

    protected void EditarEmpresa(EmpresaDetalleDto empresa) => Navigation.NavigateTo($"/empresas/editar/{empresa.Id}");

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
}