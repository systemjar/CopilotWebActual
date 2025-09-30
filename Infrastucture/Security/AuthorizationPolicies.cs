using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Infrastructure.Security
{
    public static class AuthorizationPolicies
    {
        public static void RegisterPolicies(AuthorizationOptions options)
        {
            options.AddPolicy("ContabilidadContador", policy =>
                policy.RequireClaim("Acceso", "Modulo:Contabilidad|Rol:Contador"));

            options.AddPolicy("EditarFactura", policy =>
                policy.RequireClaim("Acceso", "Permiso:EditarFactura"));

            options.AddPolicy("EmpresaAdmin", policy =>
                policy.RequireClaim("Acceso", "Empresa:00000000-0000-0000-0000-000000000001"));

            // 🔹 Agregá aquí todas tus políticas sin tocar Program.cs
        }
    }
}