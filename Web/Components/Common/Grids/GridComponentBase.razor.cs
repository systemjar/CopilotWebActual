using Application.Common.Helpers;
using Application.Common.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Common.Grids
{
    public partial class GridComponentBase<TEntity, TDto> : ComponentBase
        where TEntity : class
        where TDto : class
    {
        [Parameter]
        public GridServiceBase<TEntity, TDto> Servicio { get; set; } = default!;

        protected bool _loading = false;
        private MudDataGrid<TDto>? _grid;

        protected async Task<GridData<TDto>> LoadData(GridState<TDto> state)
        {
            _loading = true;

            var filtros = GridFiltroBuilder.ExtraerFiltros(state);

            var response = await Servicio.GetAsync(
                state.Page,
                state.PageSize,
                filtros,
                CancellationToken.None);

            _loading = false;

            return new GridData<TDto>
            {
                TotalItems = response.TotalCount,
                Items = response.Result ?? new List<TDto>()
            };
        }

        [Parameter]
        public RenderFragment ChildContent { get; set; } = default!;

        public async Task Recargar()
        {
            if (_grid is not null)
                await _grid.ReloadServerData();
        }
    }
}