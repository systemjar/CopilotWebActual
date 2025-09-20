using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Empresas
{
    public class EmpresaDetalleDto : ActualizarEmpresaDto
    {
        public DateTime FechaCreacion { get; set; }  // opcional si lo manejas
    }
}