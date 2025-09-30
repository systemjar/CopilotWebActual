using Application.DTOs.Access.Modulos;
using FluentValidation;

namespace Application.Validators.Access
{
    public class CrearModuloDtoValidator : AbstractValidator<CrearModuloDto>
    {
        public CrearModuloDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del módulo es obligatorio")
                .MaximumLength(100).WithMessage("Máximo 100 caracteres");

            RuleFor(x => x.Descripcion)
                .MaximumLength(250).WithMessage("Máximo 250 caracteres");
        }
    }
}