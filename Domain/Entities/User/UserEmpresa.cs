using Domain.Entities.Empresas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User
{
    public class UserEmpresa
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid EmpresaId { get; set; }

        public User User { get; set; } = default!;
        public Empresa Empresa { get; set; } = default!;
    }
}