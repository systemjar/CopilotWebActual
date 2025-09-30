using Application.Interfaces.Users;
using Domain.Entities.User;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Users
{
    public class UserAccessService : IUserAccessService
    {
        private readonly AppDbContext _context;

        public UserAccessService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AsignarEmpresaAsync(Guid userId, Guid empresaId)
        {
            var existe = await _context.UsersEmpresas
                .AnyAsync(ue => ue.UserId == userId && ue.EmpresaId == empresaId);

            if (!existe)
            {
                _context.UsersEmpresas.Add(new UserEmpresa
                {
                    UserId = userId,
                    EmpresaId = empresaId
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task AsignarModuloConRolAsync(Guid userId, Guid moduloId, Guid rolId)
        {
            var existe = await _context.UsersModulos
                .AnyAsync(um => um.UserId == userId && um.ModuloId == moduloId);

            if (!existe)
            {
                _context.UsersModulos.Add(new UserModulo
                {
                    UserId = userId,
                    ModuloId = moduloId,
                    RoleId = rolId
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task AsignarPermisoAsync(Guid userId, Guid permisoModuloId)
        {
            var existe = await _context.UsersPermisos
                .AnyAsync(up => up.UserId == userId && up.PermisoModuloId == permisoModuloId);

            if (!existe)
            {
                _context.UsersPermisos.Add(new UserPermiso
                {
                    UserId = userId,
                    PermisoModuloId = permisoModuloId
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<string>> GenerarClaimsAsync(Guid userId)
        {
            var claims = new List<string>();

            var empresas = await _context.UsersEmpresas
                .Where(ue => ue.UserId == userId)
                .Select(ue => $"Empresa:{ue.EmpresaId}")
                .ToListAsync();

            var modulos = await _context.UsersModulos
                .Include(um => um.Modulo)
                .Include(um => um.Role)
                .Where(um => um.UserId == userId)
                .Select(um => $"Modulo:{um.Modulo.Nombre}|Rol:{um.Role.Nombre}")
                .ToListAsync();

            var permisos = await _context.UsersPermisos
                .Include(up => up.PermisoModulo)
                .Where(up => up.UserId == userId)
                .Select(up => $"Permiso:{up.PermisoModulo.Nombre}")
                .ToListAsync();

            claims.AddRange(empresas);
            claims.AddRange(modulos);
            claims.AddRange(permisos);

            return claims;
        }
    }
}