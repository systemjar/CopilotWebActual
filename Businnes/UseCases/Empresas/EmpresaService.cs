using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Application.Interfaces.Genericos;
using Domain.Common;
using Domain.Entities.Empresas;
using Domain.Repositories.Empresas;
using FluentValidation;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

public class EmpresaService : ServiceBase<Empresa, EmpresaDetalleDto>, IEmpresaService
{
    private readonly IEmpresaRepository _repo;
    private readonly IValidator<CrearEmpresaDto> _crearValidator;
    private readonly IValidator<ActualizarEmpresaDto> _actualizarValidator;
    private readonly ILogger<EmpresaService> _logger;

    public EmpresaService(
        IEmpresaRepository repo,
        IValidator<CrearEmpresaDto> crearValidator,
        IValidator<ActualizarEmpresaDto> actualizarValidator,
        ILogger<EmpresaService> logger
    ) : base(repo)
    {
        _repo = repo;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
        _logger = logger;
    }

    public override EmpresaDetalleDto MapToDto(Empresa entity) => new()
    {
        Id = entity.Id,
        NumeroNit = entity.NumeroNit,
        NombreEmpresa = entity.NombreEmpresa,
        Activa = entity.Activa
    };

    public override Empresa MapToEntity(EmpresaDetalleDto dto) => new()
    {
        Id = dto.Id,
        NumeroNit = dto.NumeroNit,
        NombreEmpresa = dto.NombreEmpresa,
        Activa = dto.Activa
    };

    public async Task<ActionResponse<EmpresaDetalleDto>> CreateAsync(CrearEmpresaDto dto)
    {
        try
        {
            await _crearValidator.ValidateAndThrowAsync(dto);

            var empresa = new Empresa
            {
                Id = Guid.NewGuid(),
                NumeroNit = dto.NumeroNit,
                NombreEmpresa = dto.NombreEmpresa,
                Activa = dto.Activa
            };

            var creada = await _repo.CreateAsync(empresa);

            _logger.LogInformation("Empresa creada: {Nombre} - NIT: {Nit}", dto.NombreEmpresa, dto.NumeroNit);

            return ActionResponse<EmpresaDetalleDto>.Success(MapToDto(creada), 201);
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

            return ActionResponse<EmpresaDetalleDto>.Success(MapToDto(actualizada));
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

    public async Task<ActionResponse<List<EmpresaDetalleDto>>> GetEmpresasAsync(CancellationToken cancellationToken)
    {
        try
        {
            var lista = await base.GetAllAsync(cancellationToken);

            return ActionResponse<List<EmpresaDetalleDto>>.Success(lista);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener listado de empresas");
            return ActionResponse<List<EmpresaDetalleDto>>.Failure("Error interno");
        }
    }

    public async Task<ActionResponse<EmpresaDetalleDto>> GetEmpresaByIdAsync(Guid id)
    {
        try
        {
            var dto = await base.GetByIdAsync(id);
            if (dto == null)
                return ActionResponse<EmpresaDetalleDto>.Failure("Empresa no encontrada", 404);

            return ActionResponse<EmpresaDetalleDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener empresa con ID {id}");
            return ActionResponse<EmpresaDetalleDto>.Failure("Error interno");
        }
    }

    public async Task<ActionResponse<bool>> DeleteEmpresaAsync(Guid id)
    {
        try
        {
            var eliminado = await base.DeleteAsync(id);

            if (!eliminado)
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