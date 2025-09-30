using Application.DTOs.Access.Modulos;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Access
{
    public interface IModuloService
    {
        Task<ActionResponse<ModuloDto>> CreateAsync(CrearModuloDto dto);

        Task<ActionResponse<ModuloDto>> UpdateAsync(ActualizarModuloDto dto);

        Task<ActionResponse<ModuloDto>> GetModuloByIdAsync(Guid id);

        Task<ActionResponse<bool>> DeleteModuloAsync(Guid id);
    }
}