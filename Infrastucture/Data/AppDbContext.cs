using System;
using Domain.Entities.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Empresa> Empresas { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .ValueGeneratedNever();

                entity.Property(e => e.NumeroNit)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(e => e.NumeroNit)
                    .IsUnique(); // ← Evita duplicados

                entity.Property(e => e.NombreEmpresa)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Activa)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}