using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class UpdatePrescriptionCommandHandler : IRequestHandler<UpdatePrescriptionCommand, bool>
    {
        private readonly IClinicalService _clinicalService;

        public UpdatePrescriptionCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<bool> Handle(UpdatePrescriptionCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdatePrescriptionRequest
            {
                PrescriptionId = request.PrescriptionId,
                PrescriptionDate = request.PrescriptionDate,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _clinicalService.UpdatePrescriptionAsync(requestDto);
        }
    }
}
