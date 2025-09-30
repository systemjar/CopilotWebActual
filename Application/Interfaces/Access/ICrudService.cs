using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Access
{
    public interface ICrudService<TDto>
    {
        Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken);

        Task<TDto?> GetByIdAsync(Guid id);

        Task CreateAsync(TDto dto);

        Task UpdateAsync(TDto dto);

        Task DeleteAsync(Guid id);
    }
}