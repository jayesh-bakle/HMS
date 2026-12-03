using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class CreateLabResultCommandHandler : IRequestHandler<CreateLabResultCommand, string>
    {
        private readonly ILabResultService _labResultService;

        public CreateLabResultCommandHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<string> Handle(CreateLabResultCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateLabResultRequest
            {
                LabOrderItemId = request.LabOrderItemId,
                LabSampleId = request.LabSampleId,
                ResultValue = request.ResultValue,
                ResultText = request.ResultText,
                IsAbnormal = request.IsAbnormal,
                VerifiedBy = request.VerifiedBy,
                Notes = request.Notes
            };

            return await _labResultService.CreateLabResultAsync(requestDto);
        }
    }
}
