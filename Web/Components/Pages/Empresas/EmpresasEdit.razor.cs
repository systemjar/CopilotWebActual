using Application.DTOs.Empresas;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Pages.Empresas
{
    public partial class EmpresasEdit
    {
        [Parameter] public Guid Id { get; set; }
        private EmpresaFormularioDto _model = new();

        //private ActualizarEmpresaDto _empresa = new();
        private MudForm? _form;

        protected override async Task OnInitializedAsync()
        {
            var response = await EmpresaService.GetEmpresaByIdAsync(Id);
            if (response.IsSuccess && response.Result is not null)
            {
                var detalle = response.Result;

                _model = new EmpresaFormularioDto
                {
                    NumeroNit = detalle.NumeroNit,
                    NombreEmpresa = detalle.NombreEmpresa,
                    Activa = detalle.Activa
                };

                _model.PropertyChanged += (_, __) => Estado.HayCambios = _model.Modificado;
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
            if (!_form.IsValid)
            {
                Snackbar.Add("Corrige los errores antes de guardar.", Severity.Warning);
                return;
            }

            var dto = new ActualizarEmpresaDto
            {
                Id = Id,
                NumeroNit = _model.NumeroNit,
                NombreEmpresa = _model.NombreEmpresa,
                Activa = _model.Activa
            };

            var response = await EmpresaService.UpdateAsync(dto);
            if (response.IsSuccess)
            {
                Snackbar.Add("Empresa actualizada correctamente", Severity.Success);
                _model.ResetModificado();
                Estado.HayCambios = false;
                Navigation.NavigateTo("/empresas");
            }
            else
            {
                Snackbar.Add($"Error: {response.ErrorMessage}", Severity.Error);
            }
        }

        private void Cancelar()
        {
            _model.ResetModificado();         //  Marca como no modificado
            Estado.HayCambios = false;        //  Desactiva el guardia
            Navigation.NavigateTo("/empresas");
        }
    }
}