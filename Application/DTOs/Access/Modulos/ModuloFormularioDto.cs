using Application.DTOs.Common;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Application.DTOs.Access.Modulos
{
    public class ModuloFormularioDto : INotifyPropertyChanged, IFormularioDto
    {
        private string _nombre = string.Empty;
        private string? _descripcion;
        private bool _modificado;

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (_nombre != value)
                {
                    _nombre = value;
                    OnPropertyChanged();
                    Modificado = true;
                }
            }
        }

        public string? Descripcion
        {
            get => _descripcion;
            set
            {
                if (_descripcion != value)
                {
                    _descripcion = value;
                    OnPropertyChanged();
                    Modificado = true;
                }
            }
        }

        public bool Modificado
        {
            get => _modificado;
            private set
            {
                if (_modificado != value)
                {
                    _modificado = value;
                    OnPropertyChanged();
                }
            }
        }

        public void ResetModificado() => Modificado = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}