using Application.Common.Services;
using Application.DTOs.Empresas;
using Domain.Entities.Empresas;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Empresas
{
    public class EmpresaGridService : GridServiceBase<Empresa, EmpresaDetalleDto>
    {
        public EmpresaGridService(AppDbContext context) : base(context)
        {
        }

        protected override IQueryable<Empresa> AplicarFiltros(IQueryable<Empresa> query, Dictionary<string, string?> filtros)
        {
            if (filtros.TryGetValue(nameof(EmpresaDetalleDto.NombreEmpresa), out var nombre) &&
                !string.IsNullOrWhiteSpace(nombre))
            {
                query = query.Where(e => e.NombreEmpresa.ToLower().Contains(nombre.ToLower()));
            }

            if (filtros.TryGetValue(nameof(EmpresaDetalleDto.NumeroNit), out var nit) &&
                !string.IsNullOrWhiteSpace(nit))
            {
                query = query.Where(e => e.NumeroNit.ToLower().Contains(nit.ToLower()));
            }

            if (filtros.TryGetValue(nameof(EmpresaDetalleDto.Activa), out var estadoStr) &&
                bool.TryParse(estadoStr, out var estado))
            {
                query = query.Where(e => e.Activa == estado);
            }

            return query;
        }

        protected override EmpresaDetalleDto Mapear(Empresa entidad)
        {
            return new EmpresaDetalleDto
            {
                Id = entidad.Id,
                NombreEmpresa = entidad.NombreEmpresa,
                NumeroNit = entidad.NumeroNit,
                Activa = entidad.Activa
            };
        }
    }
}