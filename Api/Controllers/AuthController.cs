using Application.DTOs.Users;
using Businnes.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly ILogger<AuthController> _logger = logger;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            if (loginRequest == null)
            {
                _logger.LogWarning("Login fallido: solicitud nula");
                return BadRequest("Invalid login request");
            }

            _logger.LogInformation("Intento de login para {Email}", loginRequest.Email);
            var response = await _authService.Login(loginRequest);

            if (response.IsAuthenticated)
            {
                _logger.LogInformation("Login exitoso para {Email}", loginRequest.Email);
                return Ok(response);
            }
            else
            {
                _logger.LogWarning("Login fallido para {Email}: {Mensaje}", loginRequest.Email, response.Message);
                return Unauthorized(response.Message);
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserDto createUser)
        {
            if (createUser == null)
            {
                _logger.LogWarning("Registro fallido: solicitud nula");
                return BadRequest("Invalid registration request");
            }

            try
            {
                _logger.LogInformation("Intento de registro para {Email}", createUser.Email);
                var response = await _authService.Register(createUser);

                if (response != null)
                {
                    _logger.LogInformation("Registro exitoso para {Email}", createUser.Email);
                    return CreatedAtAction(nameof(Register), new { id = response.Id }, response);
                }
                else
                {
                    _logger.LogWarning("Registro fallido para {Email}", createUser.Email);
                    return BadRequest("Registration failed");
                }
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("duplicate") == true)
                {
                    _logger.LogWarning("Registro fallido por duplicado de correo: {Email}", createUser.Email);
                    return Conflict(new { Message = "Ese correo ya esta siendo utilizado por otro usuario", isSuccess = false });
                }

                _logger.LogError(ex, "Error de base de datos durante el registro");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.InnerException?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado durante el registro");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}