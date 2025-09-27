using Application.DTOs.Empresas;
using Domain.Entities.Empresas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businnes.Mappers.Empresas
{
    public static class EmpresaMapper
    {
        public static EmpresaResponseDto ToDto(Empresa empresa) => new()
        {
            Id = empresa.Id,
            NumeroNit = empresa.NumeroNit,
            NombreEmpresa = empresa.NombreEmpresa,
            Activa = empresa.Activa
        };

        public static Empresa ToEntity(EmpresaRequestDto dto) => new()
        {
            NumeroNit = dto.NumeroNit,
            NombreEmpresa = dto.NombreEmpresa,
            Activa = dto.Activa
        };

        public static void UpdateEntity(Empresa empresa, EmpresaRequestDto dto)
        {
            empresa.NumeroNit = dto.NumeroNit;
            empresa.NombreEmpresa = dto.NombreEmpresa;
            empresa.Activa = dto.Activa;
        }
    }
}