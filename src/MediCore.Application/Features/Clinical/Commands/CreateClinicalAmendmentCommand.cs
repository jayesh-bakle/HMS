using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class CreateClinicalAmendmentCommand : IRequest<string>
    {
        public string OriginalClinicalNoteId { get; set; } = string.Empty;
        public string AmendedBy { get; set; } = string.Empty;
        public string OriginalContent { get; set; } = string.Empty;
        public string AmendedContent { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
