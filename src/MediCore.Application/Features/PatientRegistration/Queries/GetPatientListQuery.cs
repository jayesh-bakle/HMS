using MediatR;
using MediCore.Application.Features.PatientRegistration.DTOs;

namespace MediCore.Application.Features.PatientRegistration.Queries
{
    public class GetPatientListQuery : IRequest<PatientListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string BloodGroup { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}
