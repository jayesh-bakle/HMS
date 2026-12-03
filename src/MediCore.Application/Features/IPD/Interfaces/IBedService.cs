using MediCore.Application.Features.IPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Interfaces
{
    public interface IBedService
    {
        Task<string> CreateBedAsync(string wardId, string bedNumber, string bedType, string bedStatus);
        Task<bool> UpdateBedAsync(string bedId, string bedNumber, string bedType, string bedStatus);
        Task<bool> AssignBedAsync(string bedId, string admissionId);
        Task<bool> ReleaseBedAsync(string bedId);
        Task<BedResponse> GetBedByIdAsync(string bedId);
        Task<BedListResponse> GetBedListAsync(BedSearchRequest request);
        Task<BedListResponse> GetBedAvailabilityAsync(string wardId, string bedType, string bedStatus);
        Task<bool> IsBedAvailableAsync(string bedId);
        Task<bool> IsBedOccupiedAsync(string bedId);
    }
}
