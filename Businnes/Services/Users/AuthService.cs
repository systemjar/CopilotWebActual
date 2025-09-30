using Application.DTOs.Users;
using Application.Interfaces.Users;
using Businnes.Common;
using Businnes.Interfaces;
using Businnes.Mappers.Users;
using Domain.Entities.User;
using Domain.Interfaces.Users;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Businnes.Services.Users
{
    public class AuthService : LoggedService<AuthService>, IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;
        private readonly IUserAccessService _userAccessService;

        public AuthService(
            ITokenService tokenService,
            IUserRepository userRepository,
            IUserAccessService userAccessService,
            ILogger<AuthService> logger)
            : base(logger)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _userAccessService = userAccessService;
        }

        public async Task<LoginResponseDto> Login(LoginRequestDto loginRequest)
        {
            Logger.LogInformation("Intento de login para {Email}", loginRequest.Email);

            var user = await _userRepository.GetUserByEmail(loginRequest.Email);
            var isAuthenticated = user != null && BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash);

            if (!isAuthenticated)
            {
                Logger.LogWarning("Login fallido para {Email}: credenciales incorrectas", loginRequest.Email);
                return new LoginResponseDto
                {
                    IsAuthenticated = false,
                    Token = string.Empty,
                    Message = "Credenciales incorrectas"
                };
            }

            Logger.LogInformation("Login exitoso para {Email}", loginRequest.Email);

            // 🔹 Obtener claims dinámicos
            var rawClaims = await _userAccessService.GenerarClaimsAsync(user!.Id);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("EsAdministradorGlobal", user.EsAdministradorGlobal.ToString())
            };

            claims.AddRange(rawClaims.Select(c => new Claim("Acceso", c)));

            // 🔹 Generar el token con claims personalizados
            var token = _tokenService.GenerateToken(user, claims);

            return new LoginResponseDto
            {
                IsAuthenticated = true,
                Token = token,
                Message = "Inicio de sesión exitoso"
            };
        }

        public async Task<UserResponseDto> Register(CreateUserDto createUser)
        {
            Logger.LogInformation("Intento de registro para {Email}", createUser.Email);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = createUser.Name,
                Email = createUser.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUser.Password),
                Estado = true,
                EsAdministradorGlobal = false
            };

            var createdUser = await _userRepository.CreateAsync(user);

            Logger.LogInformation("Registro exitoso para {Email}", createUser.Email);
            return UserMapper.ToDto(createdUser);
        }
    }
}