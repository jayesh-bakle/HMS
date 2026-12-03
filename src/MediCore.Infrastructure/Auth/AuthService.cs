using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediCore.Infrastructure.Persistence.Context;

namespace MediCore.Infrastructure.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<User> LoginAsync(string username, string password, string ipAddress)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return null;
            }

            // Verify password (in production, use password verification)
            if (!VerifyPassword(password, user.PasswordHash))
            {
                await _context.LoginAttempts.AddAsync(new LoginAttempt
                {
                    Username = username,
                    IpAddress = ipAddress,
                    Succeeded = false,
                    Reason = "Invalid password"
                });
                await _context.SaveChangesAsync();
                return null;
            }

            // Record successful login
            await _context.LoginAttempts.AddAsync(new LoginAttempt
            {
                Username = username,
                IpAddress = ipAddress,
                Succeeded = true
            });
            await _context.SaveChangesAsync();

            // Generate JWT token
            var token = _jwtService.GenerateToken(user);
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> RegisterAsync(User user)
        {
            // Check if user already exists
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
            {
                return null;
            }

            // Hash password
            user.PasswordHash = HashPassword(user.PasswordHash);
            user.CreatedAt = DateTime.UtcNow;
            user.Status = "Active";

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public bool ValidateCredentials(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return false;
            return VerifyPassword(password, user.PasswordHash);
        }

        public string GenerateJwtToken(User user)
        {
            return _jwtService.GenerateToken(user);
        }

        public bool RefreshToken(string token, string newToken)
        {
            // Implementation
            return true;
        }

        public bool RevokeToken(string token)
        {
            // Implementation
            return true;
        }

        public async Task<int> GetFailedLoginAttempts(string username)
        {
            return await _context.LoginAttempts
                .CountAsync(la => la.Username == username && !la.Succeeded);
        }

        public async Task<LoginAttempt> RecordFailedLogin(string username, string ipAddress)
        {
            var attempt = new LoginAttempt
            {
                Username = username,
                IpAddress = ipAddress,
                Succeeded = false,
                AttemptTime = DateTime.UtcNow
            };

            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();
            return attempt;
        }

        public async Task<LoginAttempt> RecordSuccessfulLogin(string username, string ipAddress)
        {
            var attempt = new LoginAttempt
            {
                Username = username,
                IpAddress = ipAddress,
                Succeeded = true,
                AttemptTime = DateTime.UtcNow
            };

            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();
            return attempt;
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            // In production, use proper password verification (e.g., BCrypt)
            // For now, compare hash strings
            return password == passwordHash; // Placeholder - should use BCrypt.Verify
        }
    }
}
