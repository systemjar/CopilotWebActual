using MudBlazor;

namespace Application.Common.Helpers
{
    public static class GridFiltroBuilder
    {
        public static Dictionary<string, string?> ExtraerFiltros<T>(GridState<T> state)
        {
            return state.FilterDefinitions?
                .Where(f => f.Column?.PropertyName != null && !string.IsNullOrWhiteSpace(f.Value?.ToString()))
                .ToDictionary(
                    f => f.Column!.PropertyName!,
                    f => f.Value?.ToString()
                ) ?? new Dictionary<string, string?>();
        }
    }
}