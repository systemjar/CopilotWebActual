using Application.Interfaces.Access;
using Domain.Interfaces.Genericos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Access
{
    public abstract class CrudService<TDto, TEntity> : ICrudService<TDto>
    where TEntity : class, new()
    where TDto : class, new()
    {
        protected readonly IRepository<TEntity> _repo;

        public CrudService(IRepository<TEntity> repo)
        {
            _repo = repo;
        }

        public async Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var entities = await _repo.GetAllAsync(cancellationToken);
            return entities.Select(MapToDto).ToList();
        }

        public async Task<TDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity is null ? null : MapToDto(entity);
        }

        public async Task CreateAsync(TDto dto)
        {
            var entity = MapToEntity(dto);
            await _repo.CreateAsync(entity);
        }

        public async Task UpdateAsync(TDto dto)
        {
            var entity = MapToEntity(dto);
            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id) => await _repo.DeleteAsync(id);

        // 🔹 Métodos abstractos para que cada servicio defina su propio mapeo
        protected abstract TDto MapToDto(TEntity entity);

        protected abstract TEntity MapToEntity(TDto dto);
    }
}