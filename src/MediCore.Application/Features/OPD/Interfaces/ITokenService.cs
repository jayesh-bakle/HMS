using MediCore.Application.Features.OPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Interfaces
{
    public interface ITokenService
    {
        Task<TokenResponse> GenerateTokenAsync(string appointmentId);
        Task<QueueTokenResponse> CallNextTokenAsync(string doctorId, DateTime tokenDate);
        Task<bool> CompleteTokenAsync(string tokenId);
        Task<bool> CancelTokenAsync(string tokenId, string reason);
        Task<QueueTokenResponse> GetTokenByIdAsync(string tokenId);
        Task<QueueTokenListResponse> GetQueueTokensAsync(string doctorId, DateTime tokenDate, string status);
        Task<QueueTokenListResponse> GetQueueStatisticsAsync(string doctorId, DateTime tokenDate);
        Task<bool> IsTokenValidAsync(string tokenId);
        Task<bool> IsTokenExpiredAsync(string tokenId);
    }
}
