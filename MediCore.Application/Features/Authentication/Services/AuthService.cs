using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Authentication.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Services
{
    public class AuthService : IAuthService
    {
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IApplicationDbContext context,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || !VerifyPassword(password, user.PasswordHash))
                return new AuthResult { Success = false, Message = "Invalid credentials" };

            var token = GenerateToken(user);
            return new AuthResult
            {
                Success = true,
                Token = token,
                UserId = user.Id.ToString(),
                Username = user.Username,
                Role = user.Role,
                Message = "Login successful"
            };
        }

        public async Task<AuthResult> RegisterAsync(string username, string email, string password, string role)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return new AuthResult { Success = false, Message = "Username already exists" };

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = HashPassword(password),
                Role = role,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateToken(user);
            return new AuthResult
            {
                Success = true,
                Token = token,
                UserId = user.Id.ToString(),
                Username = user.Username,
                Role = user.Role,
                Message = "Registration successful"
            };
        }

        public async Task<AuthResult> RefreshTokenAsync(string refreshToken)
        {
            return await Task.FromResult(new AuthResult { Success = false, Message = "Refresh token not implemented" });
        }

        public async Task<AuthResult> LogoutAsync(string refreshToken)
        {
            return await Task.FromResult(new AuthResult { Success = true, Message = "Logged out" });
        }

        public async Task<AuthResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            if (!Guid.TryParse(userId, out var guid))
                return new AuthResult { Success = false, Message = "Invalid user ID" };

            var user = await _context.Users.FindAsync(guid);
            if (user == null || !VerifyPassword(currentPassword, user.PasswordHash))
                return new AuthResult { Success = false, Message = "Invalid credentials" };

            user.PasswordHash = HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new AuthResult { Success = true, Message = "Password changed" };
        }

        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "MediCoreHMS-SecretKey-2024-SuperSecretKeyForJWT-TokenGeneration-AtLeast32CharsLong"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "MediCoreHMS",
                audience: _configuration["Jwt:Audience"] ?? "MediCoreHMSClients",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            return HashPassword(password) == storedHash;
        }
    }
}
