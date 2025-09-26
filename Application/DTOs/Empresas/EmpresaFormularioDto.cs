using Application.DTOs.Common;
using System.ComponentModel;

public class EmpresaFormularioDto : INotifyPropertyChanged, IFormularioDto
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _numeroNit = string.Empty;

    public string NumeroNit
    {
        get => _numeroNit;
        set
        {
            if (_numeroNit != value)
            {
                _numeroNit = value;
                Modificado = true;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NumeroNit)));
            }
        }
    }

    private string _nombreEmpresa = string.Empty;

    public string NombreEmpresa
    {
        get => _nombreEmpresa;
        set
        {
            if (_nombreEmpresa != value)
            {
                _nombreEmpresa = value;
                Modificado = true;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NombreEmpresa)));
            }
        }
    }

    private bool _activa;

    public bool Activa
    {
        get => _activa;
        set
        {
            if (_activa != value)
            {
                _activa = value;
                Modificado = true;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Activa)));
            }
        }
    }

    public bool Modificado { get; private set; } = false;

    public void ResetModificado() => Modificado = false;
}