using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabResultByIdQueryHandler : IRequestHandler<GetLabResultByIdQuery, LabResultResponse>
    {
        private readonly ILabResultService _labResultService;

        public GetLabResultByIdQueryHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<LabResultResponse> Handle(GetLabResultByIdQuery request, CancellationToken cancellationToken)
        {
            return await _labResultService.GetLabResultByIdAsync(request.LabResultId);
        }
    }
}
