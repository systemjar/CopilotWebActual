using MudBlazor;
using Web.Components.Common;

namespace Presentation.WebApp.Shared.Services
{
    public class ConfirmDialogService
    {
        private readonly IDialogService _dialogService;

        public ConfirmDialogService(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public async Task<bool> ConfirmAsync(string mensaje, string titulo = "Confirmar salida")
        {
            var parameters = new DialogParameters
            {
                { "ContentText", mensaje },
                { "ButtonText", "Salir" },
                { "Color", Color.Error }
            };

            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };

            var dialogRef = await _dialogService.ShowAsync<ConfirmDialog>(titulo, parameters, options);
            var result = await dialogRef.Result;

            if (result == null || result.Data is not bool confirmado)
                return false;

            return confirmado;
        }
    }
}