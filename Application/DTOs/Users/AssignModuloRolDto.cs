using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Users
{
    public class AssignModuloRolDto
    {
        public Guid ModuloId { get; set; }
        public Guid RolId { get; set; }
    }
}