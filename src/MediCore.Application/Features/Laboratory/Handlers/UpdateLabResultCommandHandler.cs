using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class UpdateLabResultCommandHandler : IRequestHandler<UpdateLabResultCommand, bool>
    {
        private readonly ILabResultService _labResultService;

        public UpdateLabResultCommandHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<bool> Handle(UpdateLabResultCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateLabResultRequest
            {
                LabResultId = request.LabResultId,
                ResultValue = request.ResultValue,
                ResultText = request.ResultText,
                IsAbnormal = request.IsAbnormal,
                IsVerified = request.IsVerified,
                VerifiedBy = request.VerifiedBy,
                Notes = request.Notes
            };

            return await _labResultService.UpdateLabResultAsync(requestDto);
        }
    }
}
