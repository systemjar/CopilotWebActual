using Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Empresas
{
    public interface IEmpresaRepository
    {
        Task<List<Empresa>> GetAllAsync(CancellationToken cancellationToken);

        Task<Empresa?> GetByIdAsync(int id);

        Task<Empresa> CreateAsync(Empresa empresa);

        Task<Empresa> UpdateAsync(Empresa empresa);

        Task<bool> DeleteAsync(int id);
    }
}