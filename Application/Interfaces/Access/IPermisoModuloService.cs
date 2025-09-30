using Application.DTOs.Access.Modulos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Access
{
    public interface IPermisoModuloService
    {
        Task<List<ModuloDto>> GetAllAsync();

        Task<ModuloDto?> GetByIdAsync(Guid id);

        Task CreateAsync(ModuloDto dto);

        Task UpdateAsync(ModuloDto dto);

        Task DeleteAsync(Guid id);
    }
}