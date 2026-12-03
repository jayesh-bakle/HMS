using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class RejectClinicalAmendmentCommandHandler : IRequestHandler<RejectClinicalAmendmentCommand, bool>
    {
        private readonly IClinicalService _clinicalService;

        public RejectClinicalAmendmentCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<bool> Handle(RejectClinicalAmendmentCommand request, CancellationToken cancellationToken)
        {
            return await _clinicalService.RejectClinicalAmendmentAsync(request.AmendmentId, request.RejectedBy, request.Reason);
        }
    }
}
