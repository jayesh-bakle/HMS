using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MediCore.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Hospital> Hospitals { get; }
        DbSet<User> Users { get; }
        DbSet<Role> Roles { get; }
        DbSet<Permission> Permissions { get; }
        DbSet<RolePermission> RolePermissions { get; }
        DbSet<AuditLog> AuditLogs { get; }
        DbSet<Department> Departments { get; }
        DbSet<Patient> Patients { get; }
        DbSet<Doctor> Doctors { get; }
        DbSet<Appointment> Appointments { get; }
        DbSet<ClinicalNote> ClinicalNotes { get; }
        DbSet<PatientVisit> PatientVisits { get; }
        DbSet<UserRole> UserRoles { get; }
        DbSet<HospitalConfiguration> HospitalConfigurations { get; }
        DbSet<PatientIdentifier> PatientIdentifiers { get; }
        DbSet<ClinicalAmendment> ClinicalAmendments { get; }
        DbSet<LoginAttempt> LoginAttempts { get; }
        DbSet<RefreshToken> RefreshTokens { get; }
        DbSet<Branch> Branches { get; }
        DbSet<Ward> Wards { get; }
        DbSet<Prescription> Prescriptions { get; }
        DbSet<Invoice> Invoices { get; }
        DbSet<Admission> Admissions { get; }
        DbSet<LabTest> LabTests { get; }
        DbSet<LabOrder> LabOrders { get; }
        DbSet<LabOrderItem> LabOrderItems { get; }
        DbSet<RadiologyTest> RadiologyTests { get; }
        DbSet<RadiologyOrder> RadiologyOrders { get; }
        DbSet<RadiologyOrderItem> RadiologyOrderItems { get; }
        DbSet<Product> Products { get; }
        DbSet<StockAdjustment> StockAdjustments { get; }
        DbSet<Medicine> Medicines { get; }
        DbSet<Employee> Employees { get; }
        DbSet<Payment> Payments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
