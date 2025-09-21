using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models
{
    public class FiltroTabla
    {
        public string? Texto { get; set; }     // Para búsquedas por nombre, código, etc.
        public bool? Estado { get; set; }      // Para activos/inactivos
    }
}