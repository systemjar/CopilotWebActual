using Application.DTOs.Access.Modulos;
using Application.Interfaces.Access;
using Businnes.Common;
using Domain.Common;
using Domain.Entities.User;
using Domain.Interfaces.Access;
using Domain.Interfaces.Common;
using FluentValidation;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businnes.Services.Access
{
    public class ModuloService : ServiceBase<Modulo, ModuloDto>, IModuloService
    {
        private readonly IModuloRepository _repo;
        private readonly IValidator<CrearModuloDto> _crearValidator;
        private readonly IValidator<ActualizarModuloDto> _actualizarValidator;
        private readonly AppDbContext _context;
        private readonly IAuditLogger _audit;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string UsuarioActual => _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Anonimo";

        public ModuloService(
            AppDbContext context,
            IModuloRepository repo,
            IValidator<CrearModuloDto> crearValidator,
            IValidator<ActualizarModuloDto> actualizarValidator,
            ILogger<ServiceBase<Modulo, ModuloDto>> logger,
            IAuditLogger auditLogger,
            IHttpContextAccessor httpContextAccessor
        ) : base(repo, logger)
        {
            _repo = repo;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
            _context = context;
            _audit = auditLogger;
            _httpContextAccessor = httpContextAccessor;
        }

        public override ModuloDto MapToDto(Modulo entity) => new()
        {
            Id = entity.Id,
            Nombre = entity.Nombre,
            Descripcion = entity.Descripcion
        };

        public override Modulo MapToEntity(ModuloDto dto) => new()
        {
            Id = dto.Id,
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };

        public async Task<ActionResponse<ModuloDto>> CreateAsync(CrearModuloDto dto)
        {
            try
            {
                await _crearValidator.ValidateAndThrowAsync(dto);

                var modulo = new Modulo
                {
                    Id = Guid.NewGuid(),
                    Nombre = dto.Nombre,
                    Descripcion = dto.Descripcion
                };

                var creado = await _repo.CreateAsync(modulo);

                Logger.LogInformation("Módulo creado: {Nombre} por {Usuario}", dto.Nombre, UsuarioActual);
                await _audit.LogAsync("Modulo", "Create", $"Módulo creado: {creado.Nombre}", creado.Id, UsuarioActual);

                return ActionResponse<ModuloDto>.Success(MapToDto(creado), 201);
            }
            catch (ValidationException ex)
            {
                Logger.LogWarning("Validación fallida al crear módulo: {Errores}", ex.Errors);
                return ActionResponse<ModuloDto>.Failure("Error de validación");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error inesperado al crear módulo");
                return ActionResponse<ModuloDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<ModuloDto>> UpdateAsync(ActualizarModuloDto dto)
        {
            try
            {
                await _actualizarValidator.ValidateAndThrowAsync(dto);

                var modulo = await _repo.GetByIdAsync(dto.Id);
                if (modulo is null)
                    return ActionResponse<ModuloDto>.Failure("Módulo no encontrado", 404);

                modulo.Nombre = dto.Nombre;
                modulo.Descripcion = dto.Descripcion;

                var actualizado = await _repo.UpdateAsync(modulo);

                Logger.LogInformation("Módulo actualizado: {Id} - {Nombre} por {Usuario}", dto.Id, dto.Nombre, UsuarioActual);
                await _audit.LogAsync("Modulo", "Update", $"Módulo actualizado: {dto.Nombre}", dto.Id, UsuarioActual);

                return ActionResponse<ModuloDto>.Success(MapToDto(actualizado));
            }
            catch (ValidationException ex)
            {
                Logger.LogWarning("Validación fallida al actualizar módulo: {Errores}", ex.Errors);
                return ActionResponse<ModuloDto>.Failure("Error de validación");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error al actualizar módulo con ID {ModuloId}", dto.Id);
                return ActionResponse<ModuloDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<ModuloDto>> GetModuloByIdAsync(Guid id)
        {
            try
            {
                var dto = await base.GetByIdAsync(id);
                if (dto == null)
                    return ActionResponse<ModuloDto>.Failure("Módulo no encontrado", 404);

                await _audit.LogAsync("Modulo", "Read", $"Consulta de módulo con ID: {id}", id, UsuarioActual);
                return ActionResponse<ModuloDto>.Success(dto);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error al obtener módulo con ID {ModulosId}", id);
                return ActionResponse<ModuloDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<bool>> DeleteModuloAsync(Guid id)
        {
            try
            {
                var eliminado = await base.DeleteAsync(id);
                if (!eliminado)
                    return ActionResponse<bool>.Failure("Módulo no encontrado", 404);

                Logger.LogInformation("Módulo eliminado: ID {Id} por {Usuario}", id, UsuarioActual);
                await _audit.LogAsync("Modulo", "Delete", $"Módulo eliminado con ID: {id}", id, UsuarioActual);

                return ActionResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error al eliminar módulo con ID {ModuloId}", id);
                return ActionResponse<bool>.Failure("Error interno");
            }
        }
    }
}