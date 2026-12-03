using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabTestListQueryHandler : IRequestHandler<GetLabTestListQuery, LabTestListResponse>
    {
        private readonly ILabTestService _labTestService;

        public GetLabTestListQueryHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<LabTestListResponse> Handle(GetLabTestListQuery request, CancellationToken cancellationToken)
        {
            return await _labTestService.GetLabTestListAsync(request);
        }
    }
}
