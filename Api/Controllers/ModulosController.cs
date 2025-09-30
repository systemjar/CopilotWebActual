using Application.DTOs.Access.Modulos;
using Application.Interfaces.Access;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers
{
    [Authorize(Policy = "EsAdministradorGlobal:true")]
    public class ModulosController(ICrudService<ModuloDto> service)
    : CrudController<ModuloDto>(service)
    { }
}