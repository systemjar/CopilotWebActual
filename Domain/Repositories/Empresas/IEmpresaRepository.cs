using Domain.Entities.Empresas;
using Domain.Repositories.Genericos;

namespace Domain.Repositories.Empresas
{
    public interface IEmpresaRepository : IRepository<Empresa>
    {
        Task<Empresa?> GetByNitAsync(string numeroNit);
    }
}