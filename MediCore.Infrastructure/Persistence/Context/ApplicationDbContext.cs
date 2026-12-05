using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediCore.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ClinicalNote> ClinicalNotes { get; set; }
        public DbSet<PatientVisit> PatientVisits { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<HospitalConfiguration> HospitalConfigurations { get; set; }
        public DbSet<PatientIdentifier> PatientIdentifiers { get; set; }
        public DbSet<ClinicalAmendment> ClinicalAmendments { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<LabTest> LabTests { get; set; }
        public DbSet<LabOrder> LabOrders { get; set; }
        public DbSet<LabOrderItem> LabOrderItems { get; set; }
        public DbSet<RadiologyTest> RadiologyTests { get; set; }
        public DbSet<RadiologyOrder> RadiologyOrders { get; set; }
        public DbSet<RadiologyOrderItem> RadiologyOrderItems { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Payment> Payments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships and constraints
            modelBuilder.Entity<Hospital>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Address).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired();
                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => new { e.RoleId, e.PermissionId });
                entity.HasOne(e => e.Role).WithMany(e => e.RolePermissions).HasForeignKey(e => e.RoleId);
                entity.HasOne(e => e.Permission).WithMany(e => e.RolePermissions).HasForeignKey(e => e.PermissionId);
            });
            
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EntityType).IsRequired();
                entity.Property(e => e.Action).IsRequired();
                entity.Property(e => e.Details).HasMaxLength(500);
                entity.Property(e => e.IPAddress).HasMaxLength(50);
                // Explicitly configure the PerformedBy relationship to User
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey("PerformedBy")
                      .OnDelete(DeleteBehavior.NoAction);
                // Ignore any convention-based navigation properties
                entity.Ignore("User");
                entity.Ignore("CreatedAuditLogs");
            });
            
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UHID).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DateOfBirth).IsRequired();
                entity.Property(e => e.Gender).IsRequired().HasMaxLength(20);
                entity.Property(e => e.BloodGroup).HasMaxLength(10);
                entity.Property(e => e.MaritalStatus).HasMaxLength(30);
                entity.Property(e => e.Nationality).HasMaxLength(50);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.CreatedBy).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.Property(e => e.UpdatedBy).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Specialization).HasMaxLength(50);
                entity.Property(e => e.Qualification).HasMaxLength(200);
                entity.Property(e => e.Gender).HasMaxLength(20);
                entity.Property(e => e.ContactNumber).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired().HasDefaultValue("Active");
                entity.HasOne(d => d.Hospital).WithMany().HasForeignKey(d => d.HospitalId);
            });
            
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AppointmentDate).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasDefaultValue("Scheduled");
                entity.Property(e => e.Priority).IsRequired().HasMaxLength(20).HasDefaultValue("Normal");
                entity.HasOne(a => a.Patient).WithMany().HasForeignKey(a => a.PatientId);
                entity.HasOne(a => a.Doctor).WithMany().HasForeignKey(a => a.DoctorId);
                entity.HasOne(a => a.Department).WithMany().HasForeignKey(a => a.DepartmentId);
            });
            
            modelBuilder.Entity<ClinicalNote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Content).HasColumnType("text");
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.CreatedBy).IsRequired();
                entity.HasOne(c => c.Patient).WithMany().HasForeignKey(c => c.PatientId);
            });
            
            modelBuilder.Entity<PatientVisit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VisitDate).IsRequired();
                entity.Property(e => e.VisitType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ChiefComplaint).HasMaxLength(500);
                entity.Property(e => e.VitalsRecorded).HasMaxLength(500);
                entity.Property(e => e.Diagnosis).HasMaxLength(200);
                entity.HasOne(v => v.Patient).WithMany().HasForeignKey(v => v.PatientId);
                entity.HasOne(v => v.Department).WithMany().HasForeignKey(v => v.DepartmentId);
            });
            
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId });
            });
            
            modelBuilder.Entity<HospitalConfiguration>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Language).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TimeZone).HasMaxLength(50).HasDefaultValue("UTC");
                entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("USD");
                entity.Property(e => e.NumberingSequence).HasMaxLength(50).HasDefaultValue("YYYYMMDD/NNN");
                entity.Property(e => e.DateFormat).HasMaxLength(50).HasDefaultValue("dd/MM/yyyy");
                entity.Property(e => e.NumberFormat).HasMaxLength(20).HasDefaultValue("0.00");
                entity.Property(e => e.EnablePrinting).HasDefaultValue(true);
                entity.Property(e => e.BrandingLogoUrl).HasMaxLength(500);
                entity.Property(e => e.BrandingColorPalette).HasMaxLength(500);
                entity.HasOne(hc => hc.Hospital).WithMany().HasForeignKey(hc => hc.HospitalId);
            });
            
            modelBuilder.Entity<PatientIdentifier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.IdentifierType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IdentifierValue).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IssuingAuthority).HasMaxLength(100);
                entity.Property(e => e.Notes).HasMaxLength(500);
                entity.HasOne(pi => pi.Patient).WithMany().HasForeignKey(pi => pi.PatientId);
            });
            
            modelBuilder.Entity<ClinicalAmendment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OriginalClinicalNoteId).IsRequired();
                entity.Property(e => e.AmendedBy).IsRequired();
                entity.Property(e => e.OriginalContent).HasColumnType("text");
                entity.Property(e => e.AmendedContent).HasColumnType("text");
                entity.Property(e => e.AmendmentDate).IsRequired();
                entity.Property(e => e.Reason).HasMaxLength(500);
                entity.Property(e => e.Status).IsRequired().HasDefaultValue("Pending");
                entity.HasOne(c => c.OriginalClinicalNote).WithMany().HasForeignKey(c => c.OriginalClinicalNoteId);
            });
            
            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue("Active");
                entity.HasOne(b => b.Hospital).WithMany().HasForeignKey(b => b.HospitalId);
            });
            
            modelBuilder.Entity<Ward>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.WardType).HasMaxLength(50);
                entity.Property(e => e.Status).HasDefaultValue("Active");
                entity.HasOne(w => w.Department).WithMany().HasForeignKey(w => w.DepartmentId);
            });
            
            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PatientId).IsRequired();
                entity.Property(e => e.DoctorId).IsRequired();
                entity.Property(e => e.AppointmentId).IsRequired();
                entity.Property(e => e.PrescriptionDate).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PatientId).IsRequired();
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.InvoiceDate).IsRequired();
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasDefaultValue("Pending");
            });
            
            modelBuilder.Entity<Admission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PatientId).IsRequired();
                entity.Property(e => e.WardId).IsRequired();
                entity.Property(e => e.DoctorId).IsRequired();
                entity.Property(e => e.AdmissionDate).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue("Admitted");
            });
        }
    }
}