using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class UpdateLabSampleCommandHandler : IRequestHandler<UpdateLabSampleCommand, bool>
    {
        private readonly ILabSampleService _labSampleService;

        public UpdateLabSampleCommandHandler(ILabSampleService labSampleService)
        {
            _labSampleService = labSampleService;
        }

        public async Task<bool> Handle(UpdateLabSampleCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateLabSampleRequest
            {
                LabSampleId = request.LabSampleId,
                SampleType = request.SampleType,
                ContainerType = request.ContainerType,
                CollectedBy = request.CollectedBy,
                CollectedAt = request.CollectedAt,
                Notes = request.Notes
            };

            return await _labSampleService.UpdateLabSampleAsync(requestDto);
        }
    }
}
