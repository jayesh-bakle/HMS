using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Services
{
    public class PatientService : IPatientService
    {
        private readonly IApplicationDbContext _context;

        public PatientService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreatePatientAsync(string firstName, string lastName, string phoneNumber, string email, string uhid)
        {
            var patient = new Patient
            {
                UHID = uhid,
                FirstName = firstName,
                LastName = lastName,
                MobileNumber = phoneNumber,
                Email = email,
                Status = "Active",
                CreatedAt = System.DateTime.UtcNow,
                CreatedBy = "system"
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient.UHID;
        }

        public async Task<Patient?> GetPatientByUHIDAsync(string uhid)
        {
            return await _context.Patients.FirstOrDefaultAsync(p => p.UHID == uhid);
        }

        public async Task<Patient?> GetPatientByIdAsync(string patientId)
        {
            if (System.Guid.TryParse(patientId, out var guid))
                return await _context.Patients.FindAsync(guid);
            return null;
        }

        public async Task<bool> UpdatePatientAsync(string patientId, string firstName, string lastName, string phoneNumber, string email)
        {
            if (!System.Guid.TryParse(patientId, out var guid))
                return false;

            var patient = await _context.Patients.FindAsync(guid);
            if (patient == null)
                return false;

            patient.FirstName = firstName;
            patient.LastName = lastName;
            patient.MobileNumber = phoneNumber;
            patient.Email = email;
            patient.UpdatedAt = System.DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePatientAsync(string patientId)
        {
            if (!System.Guid.TryParse(patientId, out var guid))
                return false;

            var patient = await _context.Patients.FindAsync(guid);
            if (patient == null)
                return false;

            patient.Status = "Deleted";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Patient>> GetPatientListAsync()
        {
            return await _context.Patients.Where(p => p.Status != "Deleted").ToListAsync();
        }
    }
}
