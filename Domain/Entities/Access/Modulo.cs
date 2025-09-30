using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Access
{
    public class Modulo
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        // Navegación opcional si usás permisos por módulo
        public ICollection<PermisoModulo> Permisos { get; set; } = [];
    }
}