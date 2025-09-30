using Application.DTOs.Users;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Users
{
    public class AssignEmpresaDtoValidator : AbstractValidator<AssignEmpresaDto>
    {
        public AssignEmpresaDtoValidator()
        {
            RuleFor(x => x.EmpresaId)
                .NotEmpty().WithMessage("El ID de la empresa es obligatorio");
        }
    }
}