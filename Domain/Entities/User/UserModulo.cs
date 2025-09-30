using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User
{
    public class UserModulo
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ModuloId { get; set; }
        public Guid RoleId { get; set; }

        public User User { get; set; } = null!;
        public Modulo Modulo { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}