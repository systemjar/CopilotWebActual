using Microsoft.AspNetCore.Components;
using Presentation.WebApp.Shared.Services;

public class NavigationGuardBase : ComponentBase
{
    [Inject] protected ConfirmDialogService Confirmador { get; set; } = default!;

    [Parameter] public bool ActivarProteccion { get; set; } = true;
    [Parameter] public Func<bool> HayCambios { get; set; } = () => false;

    protected async Task<bool> InterceptarNavegacion()
    {
        Console.WriteLine($"InterceptarNavegacion: ActivarProteccion={ActivarProteccion}, HayCambios={HayCambios()}");

        if (ActivarProteccion && HayCambios())
        {
            var confirmar = await Confirmador.ConfirmAsync("Tienes cambios sin guardar. ¿Deseas salir?");
            Console.WriteLine($"Confirmación del usuario: {confirmar}");
            return confirmar;
        }

        Console.WriteLine("Sin cambios, navegación permitida");
        return true;
    }
}