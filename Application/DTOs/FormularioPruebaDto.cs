using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class FormularioPruebaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Modificado { get; private set; } = false;

        public void MarcarModificado() => Modificado = true;
    }
}