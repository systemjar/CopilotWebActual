using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Users
{
    public interface IUserAccessService
    {
        Task AsignarEmpresaAsync(Guid userId, Guid empresaId);

        Task AsignarModuloConRolAsync(Guid userId, Guid moduloId, Guid rolId);

        Task AsignarPermisoAsync(Guid userId, Guid permisoModuloId);

        Task<List<string>> GenerarClaimsAsync(Guid userId);
    }
}