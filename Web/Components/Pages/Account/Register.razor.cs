using Application.DTOs.Users;
using Domain.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Web.Components.Pages.Account
{
    public partial class Register
    {
        private CreateUserDto user = new CreateUserDto();

        public string Password { get; set; } = string.Empty;
        private bool isShow;
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        [Inject] private ISnackbar Snackbar { get; set; } = null!;

        //[Inject] private HttpClient HttpClient { get; set; } = null!;
        [Inject] private IHttpClientFactory HttpClientFactory { get; set; } = null!; // Cambia esto

        [Inject] private NavigationManager NavigationManager { get; set; } = null!;
        [Inject] private IDialogService DialogService { get; set; } = null!;

        protected override void OnInitialized()
        {
            Password = user.Password;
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

        private async Task HandleRegister()
        {
            user.Role = Role.Usuario;
            var url = "api/auth/register";
            var httpClient = HttpClientFactory.CreateClient("ApiClient");

            var response = await httpClient.PostAsJsonAsync(url, user);
            if (response.IsSuccessStatusCode)
            {
                Snackbar.Add("Registro exitoso.", Severity.Success);
                NavigationManager.NavigateTo("/login");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                Snackbar.Add("El correo electrónico ya está en uso.", Severity.Warning);
            }
            else
            {
                Snackbar.Add("Error al registrar el usuario.", Severity.Error);
            }
        }
    }
}