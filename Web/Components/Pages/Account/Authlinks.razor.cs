using Businnes.Services.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Web.Components.Auth;
using Web.Services;

namespace Web.Components.Pages.Account
{
    public partial class Authlinks
    {
        private string? username;
        private string? role;

        [CascadingParameter] private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
        [Inject] private AuthStateService AuthStateService { get; set; } = null!;
        [Inject] private NavigationManager NavigationManager { get; set; } = null!;

        protected override async Task OnParametersSetAsync()
        {
            username = await AuthStateService.GetNameAsync();
            role = await AuthStateService.GetUserRoleAsync();
        }

        private async Task Logout()
        {
            if (AuthenticationStateProvider is AuthenticationProviderJWT customProvider)
            {
                await customProvider.Logout();
            }

            NavigationManager.NavigateTo("/login");
        }

        private void EditUser()
        {
            NavigationManager.NavigateTo("/profile");
        }
    }
}