using Domain.Entities.Empresas;
using Domain.Interfaces.Empresas;
using Infrastructure.Data;
using Infrastructure.Repositories.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Empresas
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