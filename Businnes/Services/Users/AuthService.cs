using Application.DTOs.Users;
using Application.Interfaces.Users;
using Businnes.Common;
using Businnes.Interfaces;
using Businnes.Mappers.Users;
using Domain.Entities.User;
using Domain.Interfaces.Users;
using Microsoft.Extensions.Logging;

namespace Businnes.Services.Users
{
    public class AuthService : LoggedService<AuthService>, IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;

        public AuthService(ITokenService tokenService, IUserRepository userRepository, ILogger<AuthService> logger)
            : base(logger)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
        }

        public async Task<LoginResponseDto> Login(LoginRequestDto loginRequest)
        {
            Logger.LogInformation("Intento de login para {Email}", loginRequest.Email);

            var user = await _userRepository.GetUserByEmail(loginRequest.Email);
            var isAuthenticated = user != null && BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash);

            if (isAuthenticated)
            {
                Logger.LogInformation("Login exitoso para {Email}", loginRequest.Email);
                var token = _tokenService.GenerateToken(user!);
                return new LoginResponseDto
                {
                    IsAuthenticated = true,
                    Token = token,
                    Message = "Inicio de sesión exitoso"
                };
            }
            else
            {
                Logger.LogWarning("Login fallido para {Email}: credenciales incorrectas", loginRequest.Email);
                return new LoginResponseDto
                {
                    IsAuthenticated = false,
                    Token = string.Empty,
                    Message = "Credenciales incorrectas"
                };
            }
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
                Role = createUser.Role
            };

            var createdUser = await _userRepository.CreateAsync(user);

            Logger.LogInformation("Registro exitoso para {Email}", createUser.Email);
            return UserMapper.ToDto(createdUser);
        }
    }
}