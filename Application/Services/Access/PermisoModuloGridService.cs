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
    public class PermisoModuloGridService : GridServiceBase<PermisoModulo, PermisoModuloDto>
    {
        public PermisoModuloGridService(AppDbContext context) : base(context)
        {
        }

        protected override IQueryable<PermisoModulo> AplicarFiltros(IQueryable<PermisoModulo> query, Dictionary<string, string?> filtros)
        {
            if (filtros.TryGetValue(nameof(PermisoModuloDto.Nombre), out var permiso) && !string.IsNullOrWhiteSpace(permiso))
            {
                query = query.Where(p => p.Nombre.ToLower().Contains(permiso.ToLower()));
            }

            return query;
        }

        protected override PermisoModuloDto Mapear(PermisoModulo entidad)
        {
            return new PermisoModuloDto
            {
                Id = entidad.Id,
                Nombre = entidad.Nombre,
                ModuloId = entidad.ModuloId
            };
        }
    }
}