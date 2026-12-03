using MediatR;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class RejectClinicalAmendmentCommand : IRequest<bool>
    {
        public string AmendmentId { get; set; } = string.Empty;
        public string RejectedBy { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
