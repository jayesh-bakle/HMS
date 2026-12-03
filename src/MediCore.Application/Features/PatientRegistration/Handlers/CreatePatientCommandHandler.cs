using MediatR;
using MediCore.Application.Features.PatientRegistration.Commands;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, string>
    {
        private readonly IPatientService _patientService;

        public CreatePatientCommandHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<string> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreatePatientRequest
            {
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

            return await _patientService.CreatePatientAsync(requestDto);
        }
    }
}
