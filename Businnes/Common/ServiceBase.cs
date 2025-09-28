using Application.Interfaces.Genericos;
using Domain.Interfaces.Genericos;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Businnes.Common
{
    public abstract class ServiceBase<TEntity, TDto> : LoggedService<ServiceBase<TEntity, TDto>>, IServiceBase<TDto>
        where TEntity : class
        where TDto : class
    {
        protected readonly IRepository<TEntity> _repository;

        protected ServiceBase(IRepository<TEntity> repository, ILogger<ServiceBase<TEntity, TDto>> logger)
            : base(logger)
        {
            _repository = repository;
        }

        public abstract TEntity MapToEntity(TDto dto);

        public abstract TDto MapToDto(TEntity entity);

        public virtual async Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return entities.Select(MapToDto).ToList();
        }

        public virtual async Task<TDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public virtual async Task<TDto> CreateAsync(TDto dto)
        {
            var entity = MapToEntity(dto);
            var created = await _repository.CreateAsync(entity);
            return MapToDto(created);
        }

        public virtual async Task<TDto?> UpdateAsync(TDto dto)
        {
            var entity = MapToEntity(dto);
            var updated = await _repository.UpdateAsync(entity);
            return MapToDto(updated);
        }

        public virtual async Task<bool> DeleteAsync(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}