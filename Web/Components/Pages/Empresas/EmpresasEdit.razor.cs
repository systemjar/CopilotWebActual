using Application.DTOs.Empresas;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Pages.Empresas
{
    public partial class EmpresasEdit
    {
        [Parameter] public Guid Id { get; set; }
        private ActualizarEmpresaDto _empresa = new();
        private MudForm? _form;

        protected override async Task OnInitializedAsync()
        {
            var response = await EmpresaService.GetEmpresaByIdAsync(Id);
            if (response.IsSuccess && response.Result is not null)
            {
                var detalle = response.Result;

                _empresa = new ActualizarEmpresaDto
                {
                    Id = detalle.Id,
                    NumeroNit = detalle.NumeroNit,
                    NombreEmpresa = detalle.NombreEmpresa,
                    Activa = detalle.Activa
                };
            }
            else
            {
                Snackbar.Add("Empresa no encontrada", Severity.Warning);
                Navigation.NavigateTo("/empresas");
            }
        }

        private async Task Actualizar()
        {
            if (_form == null)
                return;

            await _form.Validate();
            if (_form.IsValid)
            {
                var response = await EmpresaService.UpdateAsync(_empresa);
                if (response.IsSuccess)
                {
                    Snackbar.Add("Empresa actualizada correctamente", Severity.Success);
                    Navigation.NavigateTo("/empresas");
                }
                else
                {
                    Snackbar.Add($"Error: {response.ErrorMessage}", Severity.Error);
                }
            }
        }

        private void Cancelar() => Navigation.NavigateTo("/empresas");
    }
}