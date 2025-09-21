namespace Application.DTOs.Empresas
{
    public class EmpresaDetalleDto
    {
        public Guid Id { get; set; }
        public string NumeroNit { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }
}