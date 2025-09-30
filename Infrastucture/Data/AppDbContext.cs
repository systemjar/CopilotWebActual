using Domain.Entities.Common;
using Domain.Entities.Empresas;
using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Empresa> Empresas => Set<Empresa>();
        public DbSet<UserEmpresa> UsersEmpresas => Set<UserEmpresa>();
        public DbSet<Modulo> Modulos => Set<Modulo>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserModulo> UsersModulos => Set<UserModulo>();
        public DbSet<PermisoModulo> PermisosModulos => Set<PermisoModulo>();
        public DbSet<UserPermiso> UsersPermisos => Set<UserPermiso>();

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

                entity.Property(e => e.Activa).HasDefaultValue(true);
            });

            // 🔹 UserEmpresa
            modelBuilder.Entity<UserEmpresa>(entity =>
            {
                entity.HasKey(ue => ue.Id);

                entity.HasOne(ue => ue.User)
                      .WithMany()
                      .HasForeignKey(ue => ue.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ue => ue.Empresa)
                      .WithMany()
                      .HasForeignKey(ue => ue.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 🔹 UserModulo: acceso por módulo con rol específico
            modelBuilder.Entity<Modulo>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Nombre).IsRequired().HasMaxLength(100);
            });

            // 🔹 UserPermiso
            modelBuilder.Entity<UserPermiso>(entity =>
            {
                entity.HasKey(up => up.Id);

                entity.HasOne(up => up.User)
                      .WithMany()
                      .HasForeignKey(up => up.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(up => up.PermisoModulo)
                      .WithMany()
                      .HasForeignKey(up => up.PermisoModuloId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 🔹 Role: ligado a un módulo
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Nombre).IsRequired().HasMaxLength(100);
            });

            // 🔹 PermisoModulo: ligado a un módulo
            modelBuilder.Entity<PermisoModulo>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);

                entity.HasOne(p => p.Modulo)
                      .WithMany(m => m.Permisos)
                      .HasForeignKey(p => p.ModuloId)
                      .OnDelete(DeleteBehavior.Restrict); // 👈 evita ciclos
            });

            // 🔹 UserModulo
            modelBuilder.Entity<UserModulo>(entity =>
            {
                entity.HasKey(um => um.Id);

                entity.HasOne(um => um.User)
                      .WithMany()
                      .HasForeignKey(um => um.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(um => um.Modulo)
                      .WithMany()
                      .HasForeignKey(um => um.ModuloId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(um => um.Role)
                      .WithMany()
                      .HasForeignKey(um => um.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 🔹 Seed del usuario Admin
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Administrador",
                Email = "admin@miapp.com",
                PasswordHash = "$2a$11$fuy8.HzYypI5Aeub83DLu.SH5iMvqFlDljyWD4VZDR9V9FFm2SJzG", // ← reemplazar por el hash real
                Estado = true,
                EsAdministradorGlobal = true
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}