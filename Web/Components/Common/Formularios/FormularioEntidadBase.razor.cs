using Application.DTOs.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Common.Formularios
{
    public partial class FormularioEntidadBase<TDto> where TDto : IFormularioDto
    {
        [Parameter] public TDto Dto { get; set; } = default!;
        [Parameter] public RenderFragment Campos { get; set; } = default!;
        [Parameter] public string Titulo { get; set; } = "Formulario";
        [Parameter] public EventCallback OnGuardar { get; set; }
        [Parameter] public EventCallback OnCancelar { get; set; }

        private MudForm? _form;

        private async Task Guardar()
        {
            if (_form is null) return;
            await _form.Validate();
            if (!_form.IsValid) return;

            await OnGuardar.InvokeAsync();
        }

        private async Task Cancelar()
        {
            if (Dto is IFormularioDto dtoConEstado)
                dtoConEstado.ResetModificado();

            await OnCancelar.InvokeAsync();
        }
    }
}