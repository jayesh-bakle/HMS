using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabSampleByIdQueryHandler : IRequestHandler<GetLabSampleByIdQuery, LabSampleResponse>
    {
        private readonly ILabSampleService _labSampleService;

        public GetLabSampleByIdQueryHandler(ILabSampleService labSampleService)
        {
            _labSampleService = labSampleService;
        }

        public async Task<LabSampleResponse> Handle(GetLabSampleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _labSampleService.GetLabSampleByIdAsync(request.LabSampleId);
        }
    }
}
