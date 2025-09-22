using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using MudBlazor;

public partial class CrearEmpresaBase : ComponentBase
{
    [Inject] protected IEmpresaService EmpresaService { get; set; } = default!;
    [Inject] protected IValidator<CrearEmpresaDto> Validator { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    protected MudForm? _form;
    protected CrearEmpresaDto _model = new();
    protected bool _guardando = false;

    protected async Task GuardarEmpresa()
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
            var response = await EmpresaService.CreateAsync(_model);
            if (response.IsSuccess)
            {
                Snackbar.Add("Empresa creada exitosamente", MudBlazor.Severity.Success);
                _model = new CrearEmpresaDto(); // ← reinicia el modelo
                Navigation.NavigateTo("/empresas");
            }
            else
            {
                Snackbar.Add($"Error: {response.ErrorMessage}", MudBlazor.Severity.Error);
                _form.ResetValidation(); // Limpia los errores visuales y el estado de validación
                _guardando = false;
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Error inesperado: {ex.Message}", MudBlazor.Severity.Error);
            // También podrías loguearlo si tienes ILogger
        }
        finally
        {
            _guardando = false;
        }
    }

    protected void Cancelar() => Navigation.NavigateTo("/empresas");

    protected void OnValidated()
    {
        // Puedes usar esto para lógica adicional si lo necesitas
    }
}