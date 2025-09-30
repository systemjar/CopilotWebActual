using Application.DTOs.Users;
using Application.Interfaces.Users;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/user-access")]
    public class UserAccessController : ControllerBase
    {
        private readonly IUserAccessService _userAccessService;

        public UserAccessController(IUserAccessService userAccessService)
        {
            _userAccessService = userAccessService;
        }

        // 🔹 Asignar empresa
        [HttpPost("{userId}/empresa")]
        public async Task<IActionResult> AsignarEmpresa(Guid userId, [FromBody] AssignEmpresaDto dto)
        {
            await _userAccessService.AsignarEmpresaAsync(userId, dto.EmpresaId);
            return Ok("Empresa asignada correctamente");
        }

        // 🔹 Asignar módulo con rol
        [HttpPost("{userId}/modulo")]
        public async Task<IActionResult> AsignarModuloConRol(Guid userId, [FromBody] AssignModuloRolDto dto)
        {
            await _userAccessService.AsignarModuloConRolAsync(userId, dto.ModuloId, dto.RolId);
            return Ok("Módulo y rol asignados correctamente");
        }

        // 🔹 Asignar permiso
        [HttpPost("{userId}/permiso")]
        public async Task<IActionResult> AsignarPermiso(Guid userId, [FromBody] AssignPermisoDto dto)
        {
            await _userAccessService.AsignarPermisoAsync(userId, dto.PermisoModuloId);
            return Ok("Permiso asignado correctamente");
        }

        // 🔹 Obtener claims dinámicos
        [HttpGet("{userId}/claims")]
        public async Task<IActionResult> ObtenerClaims(Guid userId)
        {
            var claims = await _userAccessService.GenerarClaimsAsync(userId);
            return Ok(claims);
        }
    }
}