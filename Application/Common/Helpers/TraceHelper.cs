using Domain.Interfaces.Common;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Helpers
{
    public class TraceHelper<T>
    {
        private readonly ILogger<T> _logger;
        private readonly IAuditLogger _audit;

        public TraceHelper(ILogger<T> logger, IAuditLogger audit)
        {
            _logger = logger;
            _audit = audit;
        }

        public async Task LogAsync(string entidad, string operacion, string descripcion, Guid? entidadId = null, string? usuario = null)
        {
            _logger.LogInformation("{Entidad} - {Operacion} - {Usuario}: {Descripcion}", entidad, operacion, usuario ?? "Anonimo", descripcion);
            await _audit.LogAsync(entidad, operacion, descripcion, entidadId, usuario);
        }
    }
}