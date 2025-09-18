using Domain.Entities.General;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Empresa> Empresas { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}