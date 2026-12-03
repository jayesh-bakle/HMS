using MediatR;
using MediCore.Application.Features.PatientRegistration.DTOs;

namespace MediCore.Application.Features.PatientRegistration.Commands
{
    public class UpdatePatientCommand : IRequest<bool>
    {
        public string PatientId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public string EmergencyContactRelation { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string ExistingDiseases { get; set; } = string.Empty;
        public string PreviousSurgeries { get; set; } = string.Empty;
        public string AbhaId { get; set; } = string.Empty;
        public string ProfilePictureUrl { get; set; } = string.Empty;
    }
}
