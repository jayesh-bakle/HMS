using MediCore.Application.Features.IPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Interfaces
{
    public interface IAdmissionService
    {
        Task<string> CreateAdmissionAsync(CreateAdmissionRequest request);
        Task<bool> UpdateAdmissionAsync(UpdateAdmissionRequest request);
        Task<bool> DischargePatientAsync(string admissionId, DateTime dischargeDate, string dischargeType, string dischargeSummary, string dischargeInstructions, string dischargeCondition);
        Task<bool> TransferPatientAsync(string admissionId, string fromWardId, string toWardId, string reason);
        Task<AdmissionResponse> GetAdmissionByIdAsync(string admissionId);
        Task<AdmissionListResponse> GetAdmissionListAsync(AdmissionSearchRequest request);
        Task<AdmissionListResponse> GetAdmissionsByPatientAsync(string patientId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status);
        Task<AdmissionListResponse> GetAdmissionsByWardAsync(string wardId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status);
        Task<AdmissionListResponse> GetAdmissionsByDoctorAsync(string doctorId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status);
        Task<DischargeSummaryResponse> GetDischargeSummaryAsync(string admissionId);
        Task<bool> IsBedAvailableAsync(string bedId);
        Task<bool> IsWardAvailableAsync(string wardId);
    }
}
