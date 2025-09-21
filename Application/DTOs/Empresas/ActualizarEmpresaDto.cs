using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Empresas
{
    public class ActualizarEmpresaDto : CrearEmpresaDto
    {
        public Guid Id { get; set; }
    }
}