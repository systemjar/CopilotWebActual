using Application.DTOs.Users;
using Application.Interfaces.Users;
using Businnes.Interfaces;
using Businnes.Mappers.Users;
using Domain.Entities.User;
using Domain.Interfaces.Users;

namespace Businnes.Services.Users
{
    public class AuthService(ITokenService tokenService, IUserRepository userRepository) : IAuthService
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<LoginResponseDto> Login(LoginRequestDto loginRequest)
        {
            var user = await _userRepository.GetUserByEmail(loginRequest.Email);
            var isAuthenticated = user != null && BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash);
            if (isAuthenticated)
            {
                var token = _tokenService.GenerateToken(user!);
                return new LoginResponseDto { IsAuthenticated = true, Token = token, Message = "Inicio de sesión exitoso" };
            }
            else
            {
                return new LoginResponseDto { IsAuthenticated = false, Token = string.Empty, Message = "Credenciales incorrectas" };
            }
        }

        public async Task<UserResponseDto> Register(CreateUserDto createUser)
        {
            var user = new User
            {
                Name = createUser.Name,
                Email = createUser.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUser.Password),
                Role = createUser.Role
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return UserMapper.ToDto(createdUser);
        }
    }
}