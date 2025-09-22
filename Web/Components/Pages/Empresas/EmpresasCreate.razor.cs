using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Web.Components.Common.Services;

public partial class CrearEmpresaBase : ComponentBase
{
    [Inject] protected IEmpresaService EmpresaService { get; set; } = default!;
    [Inject] protected IValidator<CrearEmpresaDto> Validator { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected NavigationManager Navigation { get; set; } = default!;
    [Inject] private EstadoDeFormularioService Estado { get; set; } = default!;

    protected MudForm? _form;

    //protected CrearEmpresaDto _model = new();
    protected EmpresaFormularioDto _model = new(); // ← nuevo modelo enriquecido

    protected bool _guardando = false;

    protected override void OnInitialized()
    {
        _model.PropertyChanged += (_, __) => Estado.HayCambios = _model.Modificado;
    }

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

        var dto = new CrearEmpresaDto
        {
            NumeroNit = _model.NumeroNit,
            NombreEmpresa = _model.NombreEmpresa,
            Activa = _model.Activa
        };

        var result = await Validator.ValidateAsync(dto);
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
            var response = await EmpresaService.CreateAsync(dto);
            if (response.IsSuccess)
            {
                Snackbar.Add("Empresa creada exitosamente", MudBlazor.Severity.Success);
                _model = new EmpresaFormularioDto(); // ← reinicia el modelo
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