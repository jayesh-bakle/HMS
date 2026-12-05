using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string username, string password);
        Task<AuthResult> RegisterAsync(string username, string email, string password, string role);
        Task<AuthResult> RefreshTokenAsync(string refreshToken);
        Task<AuthResult> LogoutAsync(string refreshToken);
        Task<AuthResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Message { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
    }
}
