using Domain.Entities.Empresas;
using Domain.Repositories.Empresas;
using Infrastructure.Data;
using Infrastructure.Persistence.Repositories.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Empresas
{
    public class EmpresaRepository : Repository<Empresa>, IEmpresaRepository
    {
        public EmpresaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Empresa?> GetByNitAsync(string numeroNit)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.NumeroNit == numeroNit);
        }
    }
}