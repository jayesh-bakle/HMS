using MediatR;
using MediCore.Application.Features.PatientRegistration.Commands;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, bool>
    {
        private readonly IPatientService _patientService;

        public UpdatePatientCommandHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<bool> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdatePatientRequest
            {
                PatientId = request.PatientId,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                BloodGroup = request.BloodGroup,
                MaritalStatus = request.MaritalStatus,
                Nationality = request.Nationality,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                EmergencyContactRelation = request.EmergencyContactRelation,
                Allergies = request.Allergies,
                MedicalHistory = request.MedicalHistory,
                ExistingDiseases = request.ExistingDiseases,
                PreviousSurgeries = request.PreviousSurgeries,
                AbhaId = request.AbhaId,
                ProfilePictureUrl = request.ProfilePictureUrl
            };

            return await _patientService.UpdatePatientAsync(requestDto);
        }
    }
}
