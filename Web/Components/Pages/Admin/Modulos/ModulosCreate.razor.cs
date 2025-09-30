using Application.DTOs.Access.Modulos;
using Application.Interfaces.Access;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Pages.Admin.Modulos
{
    public partial class CrearModuloBase : ComponentBase
    {
        [Inject] protected IModuloService ModuloService { get; set; } = default!;
        [Inject] protected IValidator<CrearModuloDto> Validator { get; set; } = default!;
        [Inject] protected ISnackbar Snackbar { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;

        protected MudForm? _form;
        protected CrearModuloDto _model = new();
        protected bool _guardando = false;

        protected async Task GuardarModulo()
        {
            if (_form is null)
                return;

            await _form.Validate();

            if (!_form.IsValid)
            {
                Snackbar.Add("Por favor corrige los errores antes de continuar.", MudBlazor.Severity.Warning);
                return;
            }

            var result = await Validator.ValidateAsync(_model);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                    Snackbar.Add(error.ErrorMessage, MudBlazor.Severity.Error);

                _guardando = false;
                return;
            }

            _guardando = true;

            try
            {
                var response = await ModuloService.CreateAsync(_model);
                if (response.IsSuccess)
                {
                    Snackbar.Add("Módulo creado exitosamente", MudBlazor.Severity.Success);
                    _model = new CrearModuloDto();
                    Navigation.NavigateTo("/modulos");
                }
                else
                {
                    Snackbar.Add($"Error: {response.ErrorMessage}", MudBlazor.Severity.Error);
                    _form.ResetValidation();
                    _guardando = false;
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Error inesperado: {ex.Message}", MudBlazor.Severity.Error);
            }
            finally
            {
                _guardando = false;
            }
        }

        protected void Cancelar() => Navigation.NavigateTo("/modulos");

        protected void OnValidated()
        { }
    }
}