using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class CreateAdmissionCommandHandler : IRequestHandler<CreateAdmissionCommand, string>
    {
        private readonly IAdmissionService _admissionService;

        public CreateAdmissionCommandHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<string> Handle(CreateAdmissionCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateAdmissionRequest
            {
                PatientId = request.PatientId,
                WardId = request.WardId,
                DoctorId = request.DoctorId,
                AdmissionDate = request.AdmissionDate,
                AdmissionType = request.AdmissionType,
                Status = request.Status,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _admissionService.CreateAdmissionAsync(requestDto);
        }
    }
}
