using Application.Common.Models;
using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Application.Interfaces.Genericos;
using Domain.Common;
using Domain.Entities.Empresas;
using Domain.Repositories.Empresas;
using FluentValidation;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

public class EmpresaService : ServiceBase<Empresa, EmpresaDetalleDto>, IEmpresaService
{
    private readonly IEmpresaRepository _repo;
    private readonly IValidator<CrearEmpresaDto> _crearValidator;
    private readonly IValidator<ActualizarEmpresaDto> _actualizarValidator;
    private readonly ILogger<EmpresaService> _logger;
    private readonly AppDbContext _context;

    public EmpresaService(AppDbContext context,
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
        _context = context;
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

    //public async Task<ActionResponse<List<EmpresaDetalleDto>>> GetEmpresasAsync(int page, int pageSize, CancellationToken token)
    //{
    //    var query = _context.Empresas
    //        .OrderBy(e => e.NombreEmpresa)
    //        .Skip(page * pageSize)
    //        .Take(pageSize);

    //    var total = await _context.Empresas.CountAsync(token);
    //    var entities = await query.ToListAsync(token);

    //    var dtoList = entities.Select(e => new EmpresaDetalleDto
    //    {
    //        Id = e.Id,
    //        NumeroNit = e.NumeroNit,
    //        NombreEmpresa = e.NombreEmpresa,
    //        Activa = e.Activa
    //    }).ToList();

    //    return ActionResponse<List<EmpresaDetalleDto>>.Success(dtoList, total);
    //}

    public async Task<ActionResponse<List<EmpresaDetalleDto>>> GetEmpresasAsync(int page, int pageSize, FiltroTabla filtro, CancellationToken token)
    {
        var query = _context.Empresas.AsQueryable();

        var texto = filtro.Texto?.Trim().ToLower();
        if (!string.IsNullOrWhiteSpace(texto))
            query = query.Where(e => e.NumeroNit.ToLower().Contains(texto) ||
                                     e.NombreEmpresa.ToLower().Contains(texto));

        if (filtro.Estado.HasValue)
            query = query.Where(e => e.Activa == filtro.Estado.Value);

        var total = await query.CountAsync(token);

        var empresas = await query
            .OrderBy(e => e.NombreEmpresa)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(token);

        var dtoList = empresas.Select(e => new EmpresaDetalleDto
        {
            Id = e.Id,
            NumeroNit = e.NumeroNit,
            NombreEmpresa = e.NombreEmpresa,
            Activa = e.Activa
        }).ToList();

        return ActionResponse<List<EmpresaDetalleDto>>.Success(dtoList, total);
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