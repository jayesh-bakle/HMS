using MediCore.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Auth
{
    public interface IAuthService
    {
        Task<User> LoginAsync(string username, string password, string ipAddress);
        Task<User> RegisterAsync(User user);
        Task<bool> ValidateCredentialsAsync(string username, string password);
        Task<string> GenerateJwtTokenAsync(User user);
        Task<bool> RefreshTokenAsync(string token, string newToken);
        Task<bool> RevokeTokenAsync(string token);
        Task<bool> LogoutAsync(string userId, string ipAddress);
        Task<int> GetFailedLoginAttemptsAsync(string username);
        Task<LoginAttempt> RecordFailedLoginAsync(string username, string ipAddress);
        Task<LoginAttempt> RecordSuccessfulLoginAsync(string username, string ipAddress);
    }
}
