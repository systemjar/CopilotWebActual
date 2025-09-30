using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool Estado { get; set; } = true;
        //public Role Role { get; set; }

        // 🔹 Usuario con acceso total
        public bool EsAdministradorGlobal { get; set; } = false;

        // 🔹 Empresas asignadas
        public virtual ICollection<UserEmpresa> UsersEmpresas { get; set; } = new List<UserEmpresa>();

        // 🔹 Acceso por módulo con rol específico
        public virtual ICollection<UserModulo> UsersModulos { get; set; } = new List<UserModulo>();

        // 🔹 Permisos específicos dentro de módulos
        public virtual ICollection<UserPermiso> UsersPermisos { get; set; } = new List<UserPermiso>();
    }
}