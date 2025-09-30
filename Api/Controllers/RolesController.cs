using Application.DTOs.Access;
using Application.Interfaces.Access;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers
{
    [Authorize(Policy = "EsAdministradorGlobal:true")]
    public class RolesController(ICrudService<RoleDto> service)
    : CrudController<RoleDto>(service)
    { }
}