using Application.DTOs.Access.Modulos;
using Businnes.Services.Access;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MudBlazor;

namespace Web.Components.Pages.Admin.Modulos
{
    public partial class ModulosEdit
    {
        [Parameter] public Guid Id { get; set; }

        private ModuloFormularioDto _model = new();

        protected override async Task OnInitializedAsync()
        {
            var response = await ModuloService.GetModuloByIdAsync(Id);
            if (response.IsSuccess && response.Result is not null)
            {
                var detalle = response.Result;
                _model = new ModuloFormularioDto
                {
                    Nombre = detalle.Nombre,
                    Descripcion = detalle.Descripcion
                };

                _model.PropertyChanged += (_, __) => Estado.HayCambios = _model.Modificado;
            }
            else
            {
                Snackbar.Add("Módulo no encontrado", MudBlazor.Severity.Warning);
                Navigation.NavigateTo("/modulos");
            }
        }

        private async Task Actualizar()
        {
            var dto = new ActualizarModuloDto
            {
                Id = Id,
                Nombre = _model.Nombre,
                Descripcion = _model.Descripcion
            };

            var response = await ModuloService.UpdateAsync(dto);
            if (response.IsSuccess)
            {
                Snackbar.Add("Módulo actualizado correctamente", MudBlazor.Severity.Success);
                _model.ResetModificado();
                Estado.HayCambios = false;
                Navigation.NavigateTo("/modulos");
            }
            else
            {
                Snackbar.Add($"Error: {response.ErrorMessage}", MudBlazor.Severity.Error);
            }
        }

        private void Cancelar()
        {
            _model.ResetModificado();
            Estado.HayCambios = false;
            Navigation.NavigateTo("/modulos");
        }
    }
}