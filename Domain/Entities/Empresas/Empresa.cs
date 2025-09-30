using Domain.Common;
using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Empresas
{
    public class Empresa : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NumeroNit { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public bool Activa { get; set; }
        public virtual ICollection<UserEmpresa> UsersEmpresas { get; set; } = new List<UserEmpresa>();
    }
}