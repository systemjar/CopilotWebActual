using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Domain.Common;
using Domain.Entities.General;
using Domain.Repositories.Empresas;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Business.UseCases
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _repo;
        private readonly IValidator<CrearEmpresaDto> _crearValidator;
        private readonly IValidator<ActualizarEmpresaDto> _actualizarValidator;
        private readonly ILogger<EmpresaService> _logger;

        public EmpresaService(
            IEmpresaRepository repo,
            IValidator<CrearEmpresaDto> crearValidator,
            IValidator<ActualizarEmpresaDto> actualizarValidator,
            ILogger<EmpresaService> logger)
        {
            _repo = repo;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
            _logger = logger;
        }

        public async Task<ActionResponse<List<EmpresaDetalleDto>>> GetAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var empresas = await _repo.GetAllAsync(cancellationToken);

                var resultado = empresas.Select(e => new EmpresaDetalleDto
                {
                    Id = e.Id,
                    NumeroNit = e.NumeroNit,
                    NombreEmpresa = e.NombreEmpresa,
                    Activa = e.Activa
                }).ToList();

                return ActionResponse<List<EmpresaDetalleDto>>.Success(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener listado de empresas");
                return ActionResponse<List<EmpresaDetalleDto>>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<EmpresaDetalleDto>> GetByIdAsync(int id)
        {
            try
            {
                var empresa = await _repo.GetByIdAsync(id);
                if (empresa is null)
                    return ActionResponse<EmpresaDetalleDto>.Failure("Empresa no encontrada", 404);

                var dto = new EmpresaDetalleDto
                {
                    Id = empresa.Id,
                    NumeroNit = empresa.NumeroNit,
                    NombreEmpresa = empresa.NombreEmpresa,
                    Activa = empresa.Activa
                };

                return ActionResponse<EmpresaDetalleDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener empresa con ID {id}");
                return ActionResponse<EmpresaDetalleDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<EmpresaDetalleDto>> CreateAsync(CrearEmpresaDto dto)
        {
            try
            {
                await _crearValidator.ValidateAndThrowAsync(dto);

                var empresa = new Empresa
                {
                    NumeroNit = dto.NumeroNit,
                    NombreEmpresa = dto.NombreEmpresa,
                    Activa = dto.Activa
                };

                var creada = await _repo.CreateAsync(empresa);

                _logger.LogInformation("Empresa creada: {Nombre} - NIT: {Nit}", dto.NombreEmpresa, dto.NumeroNit);

                var resultado = new EmpresaDetalleDto
                {
                    Id = creada.Id,
                    NumeroNit = creada.NumeroNit,
                    NombreEmpresa = creada.NombreEmpresa,
                    Activa = creada.Activa
                };

                return ActionResponse<EmpresaDetalleDto>.Success(resultado, 201);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning("Validación fallida al crear empresa: {Errores}", ex.Errors);
                return ActionResponse<EmpresaDetalleDto>.Failure("Error de validación");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear empresa");
                return ActionResponse<EmpresaDetalleDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<EmpresaDetalleDto>> UpdateAsync(ActualizarEmpresaDto dto)
        {
            try
            {
                await _actualizarValidator.ValidateAndThrowAsync(dto);

                var empresa = await _repo.GetByIdAsync(dto.Id);
                if (empresa is null)
                    return ActionResponse<EmpresaDetalleDto>.Failure("Empresa no encontrada", 404);

                empresa.NumeroNit = dto.NumeroNit;
                empresa.NombreEmpresa = dto.NombreEmpresa;
                empresa.Activa = dto.Activa;

                var actualizada = await _repo.UpdateAsync(empresa);

                _logger.LogInformation("Empresa actualizada: {Id} - {Nombre}", dto.Id, dto.NombreEmpresa);

                var resultado = new EmpresaDetalleDto
                {
                    Id = actualizada.Id,
                    NumeroNit = actualizada.NumeroNit,
                    NombreEmpresa = actualizada.NombreEmpresa,
                    Activa = actualizada.Activa
                };

                return ActionResponse<EmpresaDetalleDto>.Success(resultado);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning("Validación fallida al actualizar empresa: {Errores}", ex.Errors);
                return ActionResponse<EmpresaDetalleDto>.Failure("Error de validación");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al actualizar empresa con ID {dto.Id}");
                return ActionResponse<EmpresaDetalleDto>.Failure("Error interno");
            }
        }

        public async Task<ActionResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var eliminada = await _repo.DeleteAsync(id);
                if (!eliminada)
                    return ActionResponse<bool>.Failure("Empresa no encontrada", 404);

                _logger.LogInformation("Empresa eliminada: ID {Id}", id);
                return ActionResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar empresa con ID {id}");
                return ActionResponse<bool>.Failure("Error interno");
            }
        }
    }
}