using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabTestByIdQueryHandler : IRequestHandler<GetLabTestByIdQuery, LabTestResponse>
    {
        private readonly ILabTestService _labTestService;

        public GetLabTestByIdQueryHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<LabTestResponse> Handle(GetLabTestByIdQuery request, CancellationToken cancellationToken)
        {
            return await _labTestService.GetLabTestByIdAsync(request.LabTestId);
        }
    }
}
