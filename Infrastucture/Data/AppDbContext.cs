using Domain.Entities.Common;
using Domain.Entities.Empresas;
using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Empresa> Empresas { get; set; }

        public DbSet<UserEmpresa> UsersEmpresas { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
            });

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

            // Configuración de UserEmpresa (relación muchos-a-muchos)
            modelBuilder.Entity<UserEmpresa>()
                .HasKey(ue => new { ue.UserId, ue.EmpresaId });

            modelBuilder.Entity<UserEmpresa>()
                .HasOne(ue => ue.User)
                .WithMany(u => u.UsersEmpresas)
                .HasForeignKey(ue => ue.UserId);

            modelBuilder.Entity<UserEmpresa>()
                .HasOne(ue => ue.Empresa)
                .WithMany(e => e.Users)
                .HasForeignKey(ue => ue.EmpresaId);

            base.OnModelCreating(modelBuilder);
        }
    }
}