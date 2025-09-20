using Application.DTOs.Empresas;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Empresas
{
    public interface IEmpresaService
    {
        Task<ActionResponse<List<EmpresaDetalleDto>>> GetAllAsync(CancellationToken cancellationToken);

        Task<ActionResponse<EmpresaDetalleDto>> GetByIdAsync(int id);

        Task<ActionResponse<EmpresaDetalleDto>> CreateAsync(CrearEmpresaDto empresa);

        Task<ActionResponse<EmpresaDetalleDto>> UpdateAsync(ActualizarEmpresaDto empresa);

        Task<ActionResponse<bool>> DeleteAsync(int id);
    }
}