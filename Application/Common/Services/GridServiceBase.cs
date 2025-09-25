using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Services
{
    public abstract class GridServiceBase<TEntity, TDto>
        where TEntity : class
        where TDto : class
    {
        protected readonly DbContext _context;

        protected GridServiceBase(DbContext context)
        {
            _context = context;
        }

        public async Task<ActionResponse<List<TDto>>> GetAsync(
    int page,
    int pageSize,
    Dictionary<string, string?> filtros,
    CancellationToken token)
        {
            var query = _context.Set<TEntity>().AsQueryable();

            query = AplicarFiltros(query, filtros);

            var total = await query.CountAsync(token);

            var datos = await query
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync(token);

            var dtos = datos.Select(Mapear).ToList();

            return ActionResponse<List<TDto>>.Success(dtos, total);
        }

        /// <summary>
        /// Aplica los filtros dinámicos según las claves del diccionario.
        /// Cada servicio hijo debe implementar esta lógica específica.
        /// </summary>
        protected abstract IQueryable<TEntity> AplicarFiltros(IQueryable<TEntity> query, Dictionary<string, string?> filtros);

        /// <summary>
        /// Mapea la entidad a su DTO correspondiente.
        /// </summary>
        protected abstract TDto Mapear(TEntity entidad);
    }
}