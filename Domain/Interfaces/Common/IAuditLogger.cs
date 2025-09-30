using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.Common
{
    public interface IAuditLogger
    {
        Task LogAsync(string entidad, string operacion, string descripcion, Guid? entidadId = null, string? usuario = null);
    }
}