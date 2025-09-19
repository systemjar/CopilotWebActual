using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Azure;
using Domain.Common;
using Domain.Entities.General;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Business.UseCases
{
    public class EmpresaService : IEmpresaService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EmpresaService> _logger;

        public EmpresaService(AppDbContext context, ILogger<EmpresaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ActionResponse<List<EmpresaDto>>> GetAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var empresas = await _context.Empresas
                    .Select(e => new EmpresaDto
                    {
                        Id = e.Id,
                        NumeroNit = e.NumeroNit,
                        NombreEmpresa = e.NombreEmpresa
                    })
                    .ToListAsync(cancellationToken); // ← Aquí se usa el token

                return ActionResponse<List<EmpresaDto>>.Success(empresas);
            }
            catch (Exception ex)
            {
                return ActionResponse<List<EmpresaDto>>.Failure("Error al obtener empresas: " + ex.Message);
            }
        }

        public async Task<ActionResponse<EmpresaDto>> GetByIdAsync(int id)
        {
            try
            {
                var empresa = await _context.Empresas.FindAsync(id);
                if (empresa == null)
                    return ActionResponse<EmpresaDto>.Failure("Empresa no encontrada", 404);

                var dto = new EmpresaDto
                {
                    Id = empresa.Id,
                    NumeroNit = empresa.NumeroNit,
                    NombreEmpresa = empresa.NombreEmpresa
                };

                return ActionResponse<EmpresaDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener empresa con ID {id}");
                return ActionResponse<EmpresaDto>.Failure("Error al obtener empresa");
            }
        }

        public async Task<ActionResponse<EmpresaDto>> CreateAsync(EmpresaDto empresaDto)
        {
            try
            {
                var empresa = new Empresa
                {
                    NumeroNit = empresaDto.NumeroNit,
                    NombreEmpresa = empresaDto.NombreEmpresa
                };

                _context.Empresas.Add(empresa);
                await _context.SaveChangesAsync();

                empresaDto.Id = empresa.Id;
                return ActionResponse<EmpresaDto>.Success(empresaDto, 201);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear empresa");
                return ActionResponse<EmpresaDto>.Failure("Error al crear empresa");
            }
        }

        public async Task<ActionResponse<EmpresaDto>> UpdateAsync(EmpresaDto empresaDto)
        {
            try
            {
                var empresa = await _context.Empresas.FindAsync(empresaDto.Id);
                if (empresa == null)
                    return ActionResponse<EmpresaDto>.Failure("Empresa no encontrada", 404);

                empresa.NumeroNit = empresaDto.NumeroNit;
                empresa.NombreEmpresa = empresaDto.NombreEmpresa;

                _context.Empresas.Update(empresa);
                await _context.SaveChangesAsync();

                return ActionResponse<EmpresaDto>.Success(empresaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al actualizar empresa con ID {empresaDto.Id}");
                return ActionResponse<EmpresaDto>.Failure("Error al actualizar empresa");
            }
        }

        public async Task<ActionResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var empresa = await _context.Empresas.FindAsync(id);
                if (empresa == null)
                    return ActionResponse<bool>.Failure("Empresa no encontrada", 404);

                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();

                return ActionResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar empresa con ID {id}");
                return ActionResponse<bool>.Failure("Error al eliminar empresa");
            }
        }
    }
}