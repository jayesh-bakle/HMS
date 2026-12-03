using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MediCore.Application.Features.Authentication.DTOs;
using Microsoft.Extensions.Configuration;

namespace MediCore.Desktop.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public AuthenticationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            var apiBaseUrl = _configuration.GetSection("ApiSettings:BaseUrl").Value ?? "https://localhost:5001/api/";
            _httpClient.BaseAddress = new Uri(apiBaseUrl);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, string ipAddress)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/login", new
            {
                request.Username,
                request.Password,
                request.RememberMe
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<LoginResponse>();
            }

            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = error?.Message ?? "Login failed"
            };
        }

        public async Task<LoginResponse> LoginAsync(string username, string password, string ipAddress)
        {
            return await LoginAsync(new LoginRequest { Username = username, Password = password }, "127.0.0.1");
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/register", request);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<RegisterResponse>();
            }

            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return new RegisterResponse
            {
                Success = false,
                ErrorMessage = error?.Message ?? "Registration failed"
            };
        }

        public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/refresh", new { RefreshToken = refreshToken });
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<RefreshTokenResponse>();
            }

            return new RefreshTokenResponse
            {
                Success = false,
                ErrorMessage = "Token refresh failed"
            };
        }

        public async Task<LogoutResponse> LogoutAsync(string refreshToken, string ipAddress)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/logout", new { RefreshToken = refreshToken });
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<LogoutResponse>();
            }

            return new LogoutResponse
            {
                Success = false,
                ErrorMessage = "Logout failed"
            };
        }

        public async Task<ChangePasswordResponse> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync($"users/{userId}/change-password", request);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ChangePasswordResponse>();
            }

            return new ChangePasswordResponse
            {
                Success = false,
                ErrorMessage = "Password change failed"
            };
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/forgot-password", request);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ForgotPasswordResponse>();
            }

            return new ForgotPasswordResponse
            {
                Success = false,
                ErrorMessage = "Password reset request failed"
            };
        }

        public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/reset-password", request);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResetPasswordResponse>();
            }

            return new ResetPasswordResponse
            {
                Success = false,
                ErrorMessage = "Password reset failed"
            };
        }

        public async Task<UserInfo> GetUserByIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"users/{userId}");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserInfo>();
            }

            return null;
        }

        public async Task<UserInfo> GetUserByUsernameAsync(string username)
        {
            var response = await _httpClient.GetAsync($"users/username/{username}");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserInfo>();
            }

            return null;
        }

        public async Task<UserInfo> GetUserByEmailAsync(string email)
        {
            var response = await _httpClient.GetAsync($"users/email/{email}");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserInfo>();
            }

            return null;
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync("auth/validate");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"users/{userId}/roles");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
            }

            return new List<string>();
        }

        public async Task<List<string>> GetUserPermissionsAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"users/{userId}/permissions");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
            }

            return new List<string>();
        }

        public async Task<bool> IsUserInRoleAsync(string userId, string role)
        {
            var roles = await GetUserRolesAsync(userId);
            return roles.Contains(role);
        }

        public async Task<bool> HasPermissionAsync(string userId, string permission)
        {
            var permissions = await GetUserPermissionsAsync(userId);
            return permissions.Contains(permission);
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/validate", new { username, password });
            return response.IsSuccessStatusCode;
        }

        public async Task<UserInfo> GetUserByIdAsync(Guid userId)
        {
            var response = await _httpClient.GetAsync($"users/{userId}");
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserInfo>();
            }

            return null;
        }

        public async Task<bool> IsEmailUniqueAsync(string email, string excludeUserId = null)
        {
            var response = await _httpClient.GetAsync($"users/check-email?email={Uri.EscapeDataString(email)}&excludeUserId={excludeUserId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> IsUsernameUniqueAsync(string username, string excludeUserId = null)
        {
            var response = await _httpClient.GetAsync($"users/check-username?username={Uri.EscapeDataString(username)}&excludeUserId={excludeUserId}");
            return response.IsSuccessStatusCode;
        }
    }
}
