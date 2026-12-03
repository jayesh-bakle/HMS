using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Queries
{
    public class GetClinicalNoteByIdQuery : IRequest<ClinicalNoteResponse>
    {
        public string ClinicalNoteId { get; set; } = string.Empty;
    }
}
