using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Interfaces
{
    public interface IPatientService
    {
        Task<string> CreatePatientAsync(string firstName, string lastName, string phoneNumber, string email, string uhid);
        Task<Patient?> GetPatientByUHIDAsync(string uhid);
        Task<Patient?> GetPatientByIdAsync(string patientId);
        Task<bool> UpdatePatientAsync(string patientId, string firstName, string lastName, string phoneNumber, string email);
        Task<bool> DeletePatientAsync(string patientId);
        Task<List<Patient>> GetPatientListAsync();
    }
}
