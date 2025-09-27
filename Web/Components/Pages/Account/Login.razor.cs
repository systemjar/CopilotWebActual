using Application.DTOs.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using System.Text.Json;
using Web.Components.Auth;
using Web.Services;

namespace Web.Components.Pages.Account
{
    public partial class Login
    {
        private readonly LoginRequestDto login = new();
        public string Password { get; set; } = string.Empty;

        //[Inject] private HttpClient HttpClient { get; set; } = null!;
        [Inject] private IHttpClientFactory HttpClientFactory { get; set; } = null!; // Cambia esto

        [Inject] private ISnackbar Snackbar { get; set; } = null!;
        [Inject] private NavigationManager NavigationManager { get; set; } = null!;
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
        [Inject] private ILoginService LoginService { get; set; } = null!;

        private bool isShow;
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        protected override void OnInitialized()
        {
            Password = login.Password;
        }

        private void ButtonTestclick()
        {
            if (isShow)
            {
                isShow = false;
                PasswordInputIcon = Icons.Material.Filled.VisibilityOff;
                PasswordInput = InputType.Password;
            }
            else
            {
                isShow = true;
                PasswordInputIcon = Icons.Material.Filled.Visibility;
                PasswordInput = InputType.Text;
            }
        }

        private async Task HandleLogin()
        {
            try
            {
                var url = "api/auth/login";
                var httpClient = HttpClientFactory.CreateClient("ApiClient");

                var response = await httpClient.PostAsJsonAsync(url, login);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var loginResponse = JsonSerializer.Deserialize<LoginResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (loginResponse != null && loginResponse.IsAuthenticated)
                    {
                        await ((AuthenticationProviderJWT)AuthenticationStateProvider).Login(loginResponse.Token);
                        NavigationManager.NavigateTo("/");
                    }
                }
                else
                {
                    Snackbar.Add("Credenciales inválidas. Inténtalo de nuevo.", Severity.Error);
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Error al iniciar sesión: {ex.Message}", Severity.Error);
            }
        }
    }
}