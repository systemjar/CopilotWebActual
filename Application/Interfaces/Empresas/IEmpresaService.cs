using Application.DTOs.Empresas;
using Application.Interfaces.Genericos;
using Domain.Common;

namespace Application.Interfaces.Empresas
{
    public interface IEmpresaService
    {
        Task<ActionResponse<EmpresaDetalleDto>> CreateAsync(CrearEmpresaDto empresa);

        Task<ActionResponse<EmpresaDetalleDto>> UpdateAsync(ActualizarEmpresaDto empresa);

        Task<ActionResponse<List<EmpresaDetalleDto>>> GetEmpresasAsync(CancellationToken cancellationToken);

        Task<ActionResponse<EmpresaDetalleDto>> GetEmpresaByIdAsync(Guid id);

        Task<ActionResponse<bool>> DeleteEmpresaAsync(Guid id);
    }
}