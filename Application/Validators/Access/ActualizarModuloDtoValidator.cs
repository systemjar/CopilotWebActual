using Application.DTOs.Access.Modulos;
using FluentValidation;

namespace Application.Validators.Access
{
    public class ActualizarModuloDtoValidator : AbstractValidator<ActualizarModuloDto>
    {
        public ActualizarModuloDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("El ID es obligatorio");

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del módulo es obligatorio")
                .MaximumLength(100).WithMessage("Máximo 100 caracteres");

            RuleFor(x => x.Descripcion)
                .MaximumLength(250).WithMessage("Máximo 250 caracteres");
        }
    }
}