using MediatR;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class ApproveClinicalAmendmentCommand : IRequest<bool>
    {
        public string AmendmentId { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
    }
}
