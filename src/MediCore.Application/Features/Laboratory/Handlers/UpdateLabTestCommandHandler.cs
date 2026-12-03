using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class UpdateLabTestCommandHandler : IRequestHandler<UpdateLabTestCommand, bool>
    {
        private readonly ILabTestService _labTestService;

        public UpdateLabTestCommandHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<bool> Handle(UpdateLabTestCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateLabTestRequest
            {
                LabTestId = request.LabTestId,
                Name = request.Name,
                Category = request.Category,
                SubCategory = request.SubCategory,
                Description = request.Description,
                Unit = request.Unit,
                ReferenceRangeMin = request.ReferenceRangeMin,
                ReferenceRangeMax = request.ReferenceRangeMax,
                ReferenceUnit = request.ReferenceUnit,
                NormalRangeText = request.NormalRangeText,
                Price = request.Price,
                IsActive = request.IsActive
            };

            return await _labTestService.UpdateLabTestAsync(requestDto);
        }
    }
}
