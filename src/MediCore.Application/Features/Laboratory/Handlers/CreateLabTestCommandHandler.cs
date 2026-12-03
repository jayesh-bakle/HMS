using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class CreateLabTestCommandHandler : IRequestHandler<CreateLabTestCommand, string>
    {
        private readonly ILabTestService _labTestService;

        public CreateLabTestCommandHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<string> Handle(CreateLabTestCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateLabTestRequest
            {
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

            return await _labTestService.CreateLabTestAsync(requestDto);
        }
    }
}
