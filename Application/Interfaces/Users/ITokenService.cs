using Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Users
{
    public interface ITokenService
    {
        string GenerateToken(User user, List<Claim> claims);
    }
}