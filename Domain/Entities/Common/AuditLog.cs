using System;

namespace Domain.Entities.Common
{
    public class AuditLog
    {
        public Guid Id { get; set; }
        public string Entidad { get; set; } = string.Empty;         // Ej: "Empresa"
        public string Operacion { get; set; } = string.Empty;       // Ej: "Create", "Update", "Delete", "Read"
        public string Descripcion { get; set; } = string.Empty;     // Detalle técnico o funcional
        public Guid? EntidadId { get; set; }                        // ID de la entidad afectada
        public DateTime Fecha { get; set; } = DateTime.UtcNow;     // Fecha de la operación
        public string? Usuario { get; set; } // Ej: "admin@empresa.com"
    }
}