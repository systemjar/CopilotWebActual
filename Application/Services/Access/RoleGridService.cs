using Application.Common.Services;
using Application.DTOs.Access;
using Domain.Entities.User;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Access
{
    public class RoleGridService : GridServiceBase<Role, RoleDto>
    {
        public RoleGridService(AppDbContext context) : base(context)
        {
        }

        protected override IQueryable<Role> AplicarFiltros(IQueryable<Role> query, Dictionary<string, string?> filtros)
        {
            if (filtros.TryGetValue(nameof(RoleDto.Nombre), out var nombre) && !string.IsNullOrWhiteSpace(nombre))
            {
                query = query.Where(r => r.Nombre.ToLower().Contains(nombre.ToLower()));
            }

            return query;
        }

        protected override RoleDto Mapear(Role entidad)
        {
            return new RoleDto
            {
                Id = entidad.Id,
                Nombre = entidad.Nombre
            };
        }
    }
}