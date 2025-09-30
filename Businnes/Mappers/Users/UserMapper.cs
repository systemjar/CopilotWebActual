using Application.DTOs.Users;
using Domain.Entities.User;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businnes.Mappers.Users
{
    public static class UserMapper
    {
        public static UserResponseDto ToDto(User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            //Role = user.Role.ToString(),
            Estado = user.Estado
        };

        public static User ToEntity(CreateUserDto dto)
        {
            return new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = dto.Password,
                //Role = dto.Role, // ✅ ya es un enum, no hay que parsear
                Estado = true
            };
        }

        public static void UpdateEntity(User user, UpdateUserDto dto)
        {
            user.Name = dto.Name;
            user.Email = dto.Email;
            //user.Role = Enum.Parse<Role>(dto.Role);
            user.Estado = dto.Estado;
        }
    }
}