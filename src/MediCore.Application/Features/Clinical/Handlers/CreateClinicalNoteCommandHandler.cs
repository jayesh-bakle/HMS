using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class CreateClinicalNoteCommandHandler : IRequestHandler<CreateClinicalNoteCommand, string>
    {
        private readonly IClinicalService _clinicalService;

        public CreateClinicalNoteCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<string> Handle(CreateClinicalNoteCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateClinicalNoteRequest
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentId = request.AppointmentId,
                Title = request.Title,
                Content = request.Content,
                Tags = request.Tags
            };

            return await _clinicalService.CreateClinicalNoteAsync(requestDto);
        }
    }
}
