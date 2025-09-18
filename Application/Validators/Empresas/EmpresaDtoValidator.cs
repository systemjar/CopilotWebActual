using Application.DTOs.Empresas;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Empresas
{
    public class EmpresaDtoValidator : AbstractValidator<EmpresaDto>
    {
        public EmpresaDtoValidator()
        {
            RuleFor(x => x.NumeroNit)
                .NotEmpty().WithMessage("El NIT es obligatorio")
                .Length(5, 20).WithMessage("Debe tener entre 5 y 20 caracteres");

            RuleFor(x => x.NombreEmpresa)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("Máximo 100 caracteres");
        }
    }
}