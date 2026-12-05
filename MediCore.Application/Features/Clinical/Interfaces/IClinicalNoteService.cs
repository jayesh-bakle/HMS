using MediCore.Application.Features.Clinical.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Interfaces
{
    public interface IClinicalNoteService
    {
        Task<ClinicalNoteResponse> CreateClinicalNoteAsync(CreateClinicalNoteRequest request);
        Task<ClinicalNoteResponse?> GetClinicalNoteByIdAsync(string id);
        Task<ClinicalNoteResponse?> UpdateClinicalNoteAsync(string id, UpdateClinicalNoteRequest request);
        Task<bool> DeleteClinicalNoteAsync(string id);
        Task<ClinicalNoteListResponse> GetClinicalNotesAsync(ClinicalNoteSearchRequest request);
        Task<ClinicalAmendmentResponse> CreateClinicalAmendmentAsync(CreateClinicalAmendmentRequest request);
    }
}
