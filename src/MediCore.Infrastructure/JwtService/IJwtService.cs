using MediCore.Domain.Entities;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Auth
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
