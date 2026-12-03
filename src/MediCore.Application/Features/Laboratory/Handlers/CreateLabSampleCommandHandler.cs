using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class CreateLabSampleCommandHandler : IRequestHandler<CreateLabSampleCommand, string>
    {
        private readonly ILabSampleService _labSampleService;

        public CreateLabSampleCommandHandler(ILabSampleService labSampleService)
        {
            _labSampleService = labSampleService;
        }

        public async Task<string> Handle(CreateLabSampleCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateLabSampleRequest
            {
                LabOrderId = request.LabOrderId,
                LabTestId = request.LabTestId,
                SampleType = request.SampleType,
                ContainerType = request.ContainerType,
                CollectedBy = request.CollectedBy,
                CollectedAt = request.CollectedAt,
                Notes = request.Notes
            };

            return await _labSampleService.CreateLabSampleAsync(requestDto);
        }
    }
}
