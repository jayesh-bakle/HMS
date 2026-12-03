using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Queries
{
    public class GetClinicalAmendmentsByNoteQuery : IRequest<ClinicalAmendmentListResponse>
    {
        public string ClinicalNoteId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
