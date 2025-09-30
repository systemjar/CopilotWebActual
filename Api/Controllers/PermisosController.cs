using Application.DTOs.Access;
using Application.Interfaces.Access;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers
{
    [Authorize(Policy = "EsAdministradorGlobal:true")]
    public class PermisosController(ICrudService<PermisoModuloDto> service)
    : CrudController<PermisoModuloDto>(service)
    { }
}