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
                .GreaterThan(0).WithMessage("El Id debe ser válido");
        }
    }
}