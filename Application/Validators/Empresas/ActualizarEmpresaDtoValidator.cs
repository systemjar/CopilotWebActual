using Application.DTOs.Empresas;
using FluentValidation;

namespace Application.Validators.Empresas
{
    public class ActualizarEmpresaDtoValidator : AbstractValidator<ActualizarEmpresaDto>
    {
        public ActualizarEmpresaDtoValidator()
        {
            Include(new CrearEmpresaDtoValidator());

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("El Id no puede estar vacío");
        }
    }
}