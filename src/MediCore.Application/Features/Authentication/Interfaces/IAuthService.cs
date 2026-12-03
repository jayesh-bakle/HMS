using MediCore.Application.Features.Authentication.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, string ipAddress);
        Task<LoginResponse> LoginAsync(string username, string password, string ipAddress);
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, string ipAddress);
        Task<LogoutResponse> LogoutAsync(string refreshToken, string ipAddress);
        Task<ChangePasswordResponse> ChangePasswordAsync(string userId, ChangePasswordRequest request);
        Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request);
        Task<UserInfo> GetUserByIdAsync(string userId);
        Task<UserInfo> GetUserByUsernameAsync(string username);
        Task<UserInfo> GetUserByEmailAsync(string email);
        Task<bool> ValidateTokenAsync(string token);
        Task<List<string>> GetUserRolesAsync(string userId);
        Task<List<string>> GetUserPermissionsAsync(string userId);
        Task<bool> IsUserInRoleAsync(string userId, string role);
        Task<bool> HasPermissionAsync(string userId, string permission);
        Task<bool> ValidateCredentialsAsync(string username, string password);
        Task<UserInfo> GetUserByIdAsync(Guid userId);
        Task<bool> IsEmailUniqueAsync(string email, string? excludeUserId = null);
        Task<bool> IsUsernameUniqueAsync(string username, string? excludeUserId = null);
    }
}
