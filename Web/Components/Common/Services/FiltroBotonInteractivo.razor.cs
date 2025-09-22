using Microsoft.AspNetCore.Components;
using System.Reflection;

namespace Web.Components.Common.Services
{
    public class FiltroBotonInteractivoBase<TFiltro> : ComponentBase
    {
        [Parameter] public TFiltro Filtro { get; set; } = default!;
        [Parameter] public EventCallback OnFiltrar { get; set; }

        protected bool HayFiltroActivo =>
            Filtro?.GetType().GetProperties().Any(p =>
                p.PropertyType == typeof(string) && !string.IsNullOrWhiteSpace((string?)p.GetValue(Filtro)) ||
                p.PropertyType == typeof(bool?) && p.GetValue(Filtro) is not null) == true;

        protected async Task Filtrar() => await OnFiltrar.InvokeAsync();

        protected async Task QuitarFiltro()
        {
            foreach (var prop in Filtro!.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanWrite) continue;

                if (prop.PropertyType == typeof(string))
                    prop.SetValue(Filtro, string.Empty);
                else if (prop.PropertyType == typeof(bool?))
                    prop.SetValue(Filtro, null);
            }

            await OnFiltrar.InvokeAsync();
        }
    }
}