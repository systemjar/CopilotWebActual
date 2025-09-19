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
        Task<ActionResponse<List<EmpresaDto>>> GetAllAsync(CancellationToken cancellationToken);

        Task<ActionResponse<EmpresaDto>> GetByIdAsync(int id);

        Task<ActionResponse<EmpresaDto>> CreateAsync(EmpresaDto empresa);

        Task<ActionResponse<EmpresaDto>> UpdateAsync(EmpresaDto empresa);

        Task<ActionResponse<bool>> DeleteAsync(int id);
    }
}