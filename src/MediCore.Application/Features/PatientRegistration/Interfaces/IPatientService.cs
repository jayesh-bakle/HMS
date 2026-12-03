using MediCore.Application.Features.PatientRegistration.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Interfaces
{
    public interface IPatientService
    {
        Task<string> CreatePatientAsync(CreatePatientRequest request);
        Task<bool> UpdatePatientAsync(UpdatePatientRequest request);
        Task<bool> DeletePatientAsync(string patientId);
        Task<string> GenerateUHIDAsync(string hospitalId);
        Task<bool> MergePatientRecordsAsync(string sourcePatientId, string targetPatientId);
        Task<PatientResponse> GetPatientByIdAsync(string patientId);
        Task<PatientResponse> GetPatientByUHIDAsync(string uhid);
        Task<PatientListResponse> GetPatientListAsync(GetPatientListRequest request);
        Task<PatientDetailResponse> GetPatientDetailAsync(string patientId);
        Task<PatientListResponse> SearchPatientsAsync(SearchPatientsRequest request);
        Task<bool> IsUHIDUniqueAsync(string uhid);
        Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber, string? excludePatientId = null);
        Task<bool> IsEmailUniqueAsync(string email, string? excludePatientId = null);
        Task<bool> IsAbhaIdUniqueAsync(string abhaId, string? excludePatientId = null);
        Task<PatientDetailResponse> GetPatientDetailAsync(string patientId);
        Task<List<PatientVisitSummary>> GetPatientVisitsAsync(string patientId, int pageNumber = 1, int pageSize = 20);
        Task<List<string>> GetPatientAllergiesAsync(string patientId);
        Task<List<string>> GetPatientMedicationsAsync(string patientId);
        Task<List<string>> GetPatientConditionsAsync(string patientId);
    }
}
