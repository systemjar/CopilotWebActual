using Application.DTOs.Users;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Users
{
    public class AssignModuloRolDtoValidator : AbstractValidator<AssignModuloRolDto>
    {
        public AssignModuloRolDtoValidator()
        {
            RuleFor(x => x.ModuloId)
                .NotEmpty().WithMessage("El ID del módulo es obligatorio");

            RuleFor(x => x.RolId)
                .NotEmpty().WithMessage("El ID del rol es obligatorio");
        }
    }
}