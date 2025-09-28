using Domain.Entities.Common;
using Domain.Interfaces.Common;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common
{
    public class AuditLogger : IAuditLogger
    {
        private readonly AppDbContext _context;

        public AuditLogger(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(string entidad, string operacion, string descripcion, Guid? entidadId = null)
        {
            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                Entidad = entidad,
                Operacion = operacion,
                Descripcion = descripcion,
                Fecha = DateTime.UtcNow,
                EntidadId = entidadId
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}