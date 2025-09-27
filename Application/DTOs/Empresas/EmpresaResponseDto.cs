using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Empresas
{
    public class EmpresaResponseDto
    {
        public Guid Id { get; set; }
        public string NumeroNit { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }
}