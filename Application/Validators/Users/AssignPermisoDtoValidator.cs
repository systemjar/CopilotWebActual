using Application.DTOs.Users;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Users
{
    public class AssignPermisoDtoValidator : AbstractValidator<AssignPermisoDto>
    {
        public AssignPermisoDtoValidator()
        {
            RuleFor(x => x.PermisoModuloId)
                .NotEmpty().WithMessage("El ID del permiso es obligatorio");
        }
    }
}