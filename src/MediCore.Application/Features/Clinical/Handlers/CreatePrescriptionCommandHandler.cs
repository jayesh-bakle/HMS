using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class CreatePrescriptionCommandHandler : IRequestHandler<CreatePrescriptionCommand, string>
    {
        private readonly IClinicalService _clinicalService;

        public CreatePrescriptionCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<string> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreatePrescriptionRequest
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentId = request.AppointmentId,
                PrescriptionDate = request.PrescriptionDate,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _clinicalService.CreatePrescriptionAsync(requestDto);
        }
    }
}
