using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, string>
    {
        private readonly IAppointmentService _appointmentService;

        public CreateAppointmentCommandHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<string> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateAppointmentRequest
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                DepartmentId = request.DepartmentId,
                AppointmentDate = request.AppointmentDate,
                Status = request.Status,
                Priority = request.Priority,
                Reason = request.Reason,
                Notes = request.Notes
            };

            return await _appointmentService.CreateAppointmentAsync(requestDto);
        }
    }
}
