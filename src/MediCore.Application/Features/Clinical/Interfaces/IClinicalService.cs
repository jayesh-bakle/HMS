using MediCore.Application.Features.Clinical.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Interfaces
{
    public interface IClinicalService
    {
        Task<string> CreateClinicalNoteAsync(CreateClinicalNoteRequest request);
        Task<bool> UpdateClinicalNoteAsync(UpdateClinicalNoteRequest request);
        Task<bool> DeleteClinicalNoteAsync(string clinicalNoteId);
        Task<ClinicalNoteResponse> GetClinicalNoteByIdAsync(string clinicalNoteId);
        Task<ClinicalNoteListResponse> GetClinicalNotesByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, List<string> tags, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<ClinicalNoteListResponse> GetClinicalNotesByDoctorAsync(string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<ClinicalNoteListResponse> SearchClinicalNotesAsync(string searchTerm, string patientId, string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, List<string> tags, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<string> CreatePrescriptionAsync(CreatePrescriptionRequest request);
        Task<bool> UpdatePrescriptionAsync(UpdatePrescriptionRequest request);
        Task<bool> DeletePrescriptionAsync(string prescriptionId);
        Task<PrescriptionResponse> GetPrescriptionByIdAsync(string prescriptionId);
        Task<PrescriptionListResponse> GetPrescriptionsByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<PrescriptionListResponse> GetPrescriptionsByDoctorAsync(string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<string> CreateClinicalAmendmentAsync(CreateClinicalAmendmentRequest request);
        Task<bool> ApproveClinicalAmendmentAsync(string amendmentId, string approvedBy);
        Task<bool> RejectClinicalAmendmentAsync(string amendmentId, string rejectedBy, string reason);
        Task<ClinicalAmendmentListResponse> GetClinicalAmendmentsAsync(string clinicalNoteId, string status, int pageNumber, int pageSize);
        Task<ClinicalAmendmentListResponse> GetClinicalAmendmentsByNoteAsync(string clinicalNoteId, string status, int pageNumber, int pageSize);
    }
}
