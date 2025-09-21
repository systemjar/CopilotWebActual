using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Genericos
{
    public interface IServiceBase<TDto>
    {
        Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken);

        Task<TDto?> GetByIdAsync(Guid id);

        Task<TDto> CreateAsync(TDto dto);

        Task<TDto?> UpdateAsync(TDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}