using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class UpdateClinicalNoteCommand : IRequest<bool>
    {
        public string ClinicalNoteId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
    }
}
