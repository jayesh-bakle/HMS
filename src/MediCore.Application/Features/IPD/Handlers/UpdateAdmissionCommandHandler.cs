using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class UpdateAdmissionCommandHandler : IRequestHandler<UpdateAdmissionCommand, bool>
    {
        private readonly IAdmissionService _admissionService;

        public UpdateAdmissionCommandHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<bool> Handle(UpdateAdmissionCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateAdmissionRequest
            {
                AdmissionId = request.AdmissionId,
                WardId = request.WardId,
                DoctorId = request.DoctorId,
                DischargeDate = request.DischargeDate,
                Status = request.Status,
                Notes = request.Notes
            };

            return await _admissionService.UpdateAdmissionAsync(requestDto);
        }
    }
}
