using Domain.Entities.Empresas;
using Domain.Interfaces.Genericos;

namespace Domain.Interfaces.Empresas
{
    public interface IEmpresaRepository : IRepository<Empresa>
    {
        Task<Empresa?> GetByNitAsync(string numeroNit);
    }
}