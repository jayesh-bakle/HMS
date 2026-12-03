using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BCrypt.Net;
using Microsoft.Extensions.Logging;

namespace MediCore.Application.Features.Authentication.Services
{
    public class AuthService : IAuthService
    {
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IApplicationDbContext context,
            IConfiguration configuration,
            IJwtService jwtService,
            ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, string ipAddress)
        {
            return await LoginAsync(request.Username, request.Password, ipAddress);
        }

        public async Task<LoginResponse> LoginAsync(string username, string password, string ipAddress)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Username == username || u.Email == username);

                if (user == null || !user.IsActive)
                {
                    await RecordFailedLoginAsync(username, ipAddress, "User not found or inactive");
                    return new LoginResponse
                    {
                        Success = false,
                        ErrorMessage = "Invalid username or password"
                    };
                }

                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    await RecordFailedLoginAsync(username, ipAddress, "Invalid password");
                    return new LoginResponse
                    {
                        Success = false,
                        ErrorMessage = "Invalid username or password"
                    };
                }

                // Record successful login
                await RecordSuccessfulLoginAsync(user.Id.ToString(), ipAddress);

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshToken = _jwtService.GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                // Save refresh token
                var refreshTokenEntity = new RefreshToken
                {
                    Token = refreshToken,
                    UserId = user.Id,
                    ExpiresAt = refreshTokenExpiry,
                    CreatedAt = DateTime.UtcNow,
                    CreatedByIp = ipAddress
                };

                _context.RefreshTokens.Add(refreshTokenEntity);
                await _context.SaveChangesAsync();

                // Update last login
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Get roles and permissions
                var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
                var permissions = await GetUserPermissionsAsync(user.Id.ToString());

                var userInfo = new UserInfo
                {
                    Id = user.Id.ToString(),
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Roles = roles,
                    Permissions = await GetUserPermissionsAsync(user.Id.ToString()),
                    HospitalId = user.HospitalId?.ToString() ?? string.Empty,
                    DepartmentId = user.DepartmentId?.ToString() ?? string.Empty
                };

                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshTokenEntity = new RefreshToken
                {
                    Token = _jwtService.GenerateRefreshToken(),
                    UserId = user.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow,
                    CreatedByIp = ipAddress
                };

                _context.RefreshTokens.Add(refreshTokenEntity);
                await _context.SaveChangesAsync();

                return new LoginResponse
                {
                    Success = true,
                    AccessToken = _jwtService.GenerateAccessToken(user),
                    RefreshToken = refreshTokenEntity.Token,
                    AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7),
                    User = userInfo
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {Username}", username);
                return new LoginResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred during login"
                };
            }
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if username or email already exists
                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        ErrorMessage = "Username already exists"
                    };
                }

                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        ErrorMessage = "Email already registered"
                    };
                }

                // Hash password
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Get default role
                var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
                if (defaultRole == null)
                {
                    defaultRole = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = "User",
                        Description = "Default user role",
                        Status = "Active",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Roles.Add(defaultRole);
                    await _context.SaveChangesAsync();
                }

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = Guid.Empty, // System
                    Status = "Active"
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Assign default role
                var userRole = new UserRole
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    RoleId = defaultRole.Id,
                    AssignedAt = DateTime.UtcNow,
                    AssignedBy = Guid.Empty
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();

                return new RegisterResponse
                {
                    Success = true,
                    UserId = user.Id.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user {Username}", request.Username);
                return new RegisterResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred during registration"
                };
            }
        }

        public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            try
            {
                var storedToken = await _context.RefreshTokens
                    .Include(rt => rt.User)
                    .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (storedToken == null)
                {
                    return new RefreshTokenResponse
                    {
                        Success = false,
                        ErrorMessage = "Invalid refresh token"
                    };
                }

                if (storedToken.IsRevoked)
                {
                    return new RefreshTokenResponse
                    {
                        Success = false,
                        ErrorMessage = "Refresh token has been revoked"
                    };
                }

                if (storedToken.ExpiresAt < DateTime.UtcNow)
                {
                    return new RefreshTokenResponse
                    {
                        Success = false,
                        ErrorMessage = "Refresh token has expired"
                    };
                }

                var user = storedToken.User;
                if (user == null || !user.IsActive)
                {
                    return new RefreshTokenResponse
                    {
                        Success = false,
                        ErrorMessage = "User not found or inactive"
                    };
                }

                // Revoke old token
                storedToken.IsRevoked = true;
                storedToken.RevokedAt = DateTime.UtcNow;
                storedToken.RevokedByIp = ""; // We don't track IP for revocation in this simple version

                // Generate new tokens
                var newAccessToken = _jwtService.GenerateAccessToken(user);
                var newRefreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                var newRefreshTokenEntity = new RefreshToken
                {
                    Token = newRefreshToken,
                    UserId = user.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow,
                    CreatedByIp = "" // We could track IP here
                };

                _context.RefreshTokens.Add(newRefreshTokenEntity);

                // Revoke old token
                storedToken.IsRevoked = true;
                storedToken.RevokedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return new RefreshTokenResponse
                {
                    Success = true,
                    AccessToken = _jwtService.GenerateAccessToken(storedToken.User),
                    RefreshToken = newRefreshTokenEntity.Token,
                    AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");
                return new RefreshTokenResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred while refreshing token"
                };
            }
        }

        public async Task<LogoutResponse> LogoutAsync(string refreshToken, string ipAddress)
        {
            try
            {
                var storedToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (storedToken != null)
                {
                    storedToken.IsRevoked = true;
                    storedToken.RevokedAt = DateTime.UtcNow;
                    storedToken.RevokedByIp = ipAddress;
                    await _context.SaveChangesAsync();
                }

                return new LogoutResponse
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return new LogoutResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred during logout"
                };
            }
        }

        public async Task<ChangePasswordResponse> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            try
            {
                if (!Guid.TryParse(userId, out var userGuid))
                {
                    return new ChangePasswordResponse
                    {
                        Success = false,
                        ErrorMessage = "Invalid user ID"
                    };
                }

                var user = await _context.Users.FindAsync(userGuid);
                if (user == null)
                {
                    return new ChangePasswordResponse
                    {
                        Success = false,
                        ErrorMessage = "User not found"
                    };
                }

                if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    return new ChangePasswordResponse
                    {
                        Success = false,
                        ErrorMessage = "Current password is incorrect"
                    };
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                user.UpdatedAt = DateTime.UtcNow;
                user.UpdatedBy = Guid.Parse(userId);

                await _context.SaveChangesAsync();

                // Revoke all refresh tokens for security
                var refreshTokens = await _context.RefreshTokens
                    .Where(rt => rt.UserId == userGuid && !rt.IsRevoked)
                    .ToListAsync();

                foreach (var token in refreshTokens)
                {
                    token.IsRevoked = true;
                    token.RevokedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return new ChangePasswordResponse
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user {UserId}", userId);
                return new ChangePasswordResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred while changing password"
                };
            }
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                
                // Always return success to prevent email enumeration
                return new ForgotPasswordResponse
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in forgot password for email {Email}", request.Email);
                return new ForgotPasswordResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred"
                };
            }
        }

        public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request)
        {
            try
            {
                // In a real implementation, you would validate the reset token
                // For now, we'll just return success
                return new ResetPasswordResponse
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password");
                return new ResetPasswordResponse
                {
                    Success = false,
                    ErrorMessage = "An error occurred while resetting password"
                };
            }
        }

        public async Task<UserInfo> GetUserByIdAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return null;

            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userGuid);

            if (user == null)
                return null;

            return MapToUserInfo(user);
        }

        public async Task<UserInfo> GetUserByUsernameAsync(string username)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return null;

            return MapToUserInfo(user);
        }

        public async Task<UserInfo> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return null;

            return MapToUserInfo(user);
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var principal = _jwtService.GetPrincipalFromExpiredToken(token);
                return principal != null;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return new List<string>();

            return await _context.UserRoles
                .Where(ur => ur.UserId == userGuid)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role.Name)
                .ToListAsync();
        }

        public async Task<List<string>> GetUserPermissionsAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return new List<string>();

            var roles = await _context.UserRoles
                .Where(ur => ur.UserId == userGuid)
                .Include(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                .SelectMany(ur => r.RolePermissions.Select(rp => rp.Permission.Name))
                .Distinct()
                .ToListAsync();

            return roles;
        }

        public async Task<bool> IsUserInRoleAsync(string userId, string role)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return false;

            return await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userGuid && ur.Role.Name == role);
        }

        public async Task<bool> HasPermissionAsync(string userId, string permission)
        {
            var permissions = await GetUserPermissionsAsync(userId);
            return permissions.Contains(permission);
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == username);

            if (user == null || !user.IsActive)
                return false;

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        public async Task<UserInfo> GetUserByIdAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            return MapToUserInfo(user);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, string? excludeUserId = null)
        {
            var query = _context.Users.Where(u => u.Email == email);
            
            if (Guid.TryParse(excludeUserId, out var excludeGuid))
            {
                query = query.Where(u => u.Id != excludeGuid);
            }

            return !await query.AnyAsync();
        }

        public async Task<bool> IsUsernameUniqueAsync(string username, string? excludeUserId = null)
        {
            var query = _context.Users.Where(u => u.Username == username);
            
            if (Guid.TryParse(excludeUserId, out var excludeGuid))
            {
                query = query.Where(u => u.Id != excludeGuid);
            }

            return !await query.AnyAsync();
        }

        private async Task RecordFailedLoginAsync(string username, string ipAddress, string reason)
        {
            var attempt = new LoginAttempt
            {
                Username = username,
                IpAddress = ipAddress,
                Succeeded = false,
                AttemptTime = DateTime.UtcNow,
                Reason = reason
            };

            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();
        }

        private async Task RecordSuccessfulLoginAsync(string userId, string ipAddress)
        {
            var attempt = new LoginAttempt
            {
                Username = userId,
                IpAddress = ipAddress,
                Succeeded = true,
                AttemptTime = DateTime.UtcNow
            };

            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();
        }

        private UserInfo MapToUserInfo(User user)
        {
            var roles = user.UserRoles?.Select(ur => ur.Role?.Name).Where(r => !string.IsNullOrEmpty(r)).ToList() ?? new List<string>();
            
            return new UserInfo
            {
                Id = user.Id.ToString(),
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Roles = roles,
                Permissions = new List<string>(), // Will be populated separately
                HospitalId = user.HospitalId?.ToString() ?? string.Empty,
                DepartmentId = user.DepartmentId?.ToString() ?? string.Empty
            };
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
