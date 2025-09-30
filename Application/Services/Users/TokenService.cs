using Application.Interfaces.Users;
using Domain.Entities.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Users
{
    public class TokenService(IConfiguration config) : ITokenService
    {
        private readonly string secretKey = config["Jwt:key"]!;

        public string GenerateToken(User user, List<Claim> claims)
        {
            var keyBytes = Encoding.ASCII.GetBytes(secretKey);
            // 🔹 Claims base del usuario
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
            claims.Add(new Claim("Nombre", user.Name));
            claims.Add(new Claim("EsAdministradorGlobal", user.EsAdministradorGlobal.ToString()));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenConfig = tokenHandler.CreateToken(tokenDescriptor);

            string tokenCreado = tokenHandler.WriteToken(tokenConfig);
            return tokenCreado;
        }
    }
}