using MediCore.Application.Features.IPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Interfaces
{
    public interface IAdmissionService
    {
        Task<AdmissionResponse> CreateAdmissionAsync(CreateAdmissionRequest request);
        Task<AdmissionResponse?> GetAdmissionByIdAsync(string id);
        Task<AdmissionResponse?> UpdateAdmissionAsync(string id, UpdateAdmissionRequest request);
        Task<bool> DeleteAdmissionAsync(string id);
        Task<AdmissionListResponse> GetAdmissionsAsync(string? status = null, int pageNumber = 1, int pageSize = 20);
    }
}
