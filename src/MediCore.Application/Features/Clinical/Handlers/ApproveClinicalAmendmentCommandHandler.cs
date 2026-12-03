using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class ApproveClinicalAmendmentCommandHandler : IRequestHandler<ApproveClinicalAmendmentCommand, bool>
    {
        private readonly IClinicalService _clinicalService;

        public ApproveClinicalAmendmentCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<bool> Handle(ApproveClinicalAmendmentCommand request, CancellationToken cancellationToken)
        {
            return await _clinicalService.ApproveClinicalAmendmentAsync(request.AmendmentId, request.ApprovedBy);
        }
    }
}
