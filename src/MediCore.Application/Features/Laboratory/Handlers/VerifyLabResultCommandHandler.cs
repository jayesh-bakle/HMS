using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class VerifyLabResultCommandHandler : IRequestHandler<VerifyLabResultCommand, bool>
    {
        private readonly ILabResultService _labResultService;

        public VerifyLabResultCommandHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<bool> Handle(VerifyLabResultCommand request, CancellationToken cancellationToken)
        {
            return await _labResultService.VerifyLabResultAsync(request.LabResultId, request.VerifiedBy);
        }
    }
}
