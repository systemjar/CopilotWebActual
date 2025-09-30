using Application.Common.Services;
using Application.DTOs.Access.Modulos;
using Domain.Entities.User;
using Infrastructure.Data;

namespace Application.Services.Access
{
    public class ModuloGridService : GridServiceBase<Modulo, ModuloDto>
    {
        public ModuloGridService(AppDbContext context) : base(context)
        {
        }

        protected override IQueryable<Modulo> AplicarFiltros(IQueryable<Modulo> query, Dictionary<string, string?> filtros)
        {
            if (filtros.TryGetValue(nameof(ModuloDto.Nombre), out var nombre) && !string.IsNullOrWhiteSpace(nombre))
            {
                query = query.Where(m => m.Nombre.ToLower().Contains(nombre.ToLower()));
            }

            if (filtros.TryGetValue(nameof(ModuloDto.Descripcion), out var descripcion) && !string.IsNullOrWhiteSpace(descripcion))
            {
                query = query.Where(m => m.Descripcion!.ToLower().Contains(descripcion.ToLower()));
            }

            return query;
        }

        protected override ModuloDto Mapear(Modulo entidad)
        {
            return new ModuloDto
            {
                Id = entidad.Id,
                Nombre = entidad.Nombre,
                Descripcion = entidad.Descripcion
            };
        }
    }
}