using Application.DTOs.Empresas;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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