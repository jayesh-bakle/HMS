using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediCore.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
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
                entity.Property(e => e.Description).IsMaxLength(200);
                entity.Property(e => e.Status).HasDefaultValue("Active");
            });
            
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).IsMaxLength(200);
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
                entity.Property(e => e.Details).IsMaxLength(500);
                entity.Property(e => e.IPAddress).IsMaxLength(50);
            });
            
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description).IsMaxLength(500);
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
                entity.Property(e => e.BloodGroup).IsMaxLength(10);
                entity.Property(e => e.MaritalStatus).IsMaxLength(30);
                entity.Property(e => e.Nationality).IsMaxLength(50);
                entity.Property(e => e.Address).IsRequired().IsMaxLength(500);
                entity.Property(e => e.PhoneNumber).IsRequired().IsMaxLength(20);
                entity.Property(e => e.Email).IsMaxLength(100);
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
                entity.Property(e => e.Specialization).IsMaxLength(50);
                entity.Property(e => e.Qualification).IsMaxLength(200);
                entity.Property(e => e.Gender).IsMaxLength(20);
                entity.Property(e => e.ContactNumber).IsMaxLength(50);
                entity.Property(e => e.Email).IsMaxLength(100);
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
                entity.Property(e => e.Content).IsColumnType("nvarchar(max)");
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.CreatedBy).IsRequired();
                entity.HasOne(c => c.Patient).WithMany().HasForeignKey(c => c.PatientId);
            });
            
            modelBuilder.Entity<PatientVisit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VisitDate).IsRequired();
                entity.Property(e => e.VisitType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ChiefComplaint).IsMaxLength(500);
                entity.Property(e => e.VitalsRecorded).IsMaxLength(500);
                entity.Property(e => e.Diagnosis).IsMaxLength(200);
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
                entity.Property(e => e.TimeZone).IsMaxLength(50).HasDefaultValue("UTC");
                entity.Property(e => e.Currency).IsMaxLength(10).HasDefaultValue("USD");
                entity.Property(e => e.NumberingSequence).IsMaxLength(50).HasDefaultValue("YYYYMMDD/NNN");
                entity.Property(e => e.DateFormat).IsMaxLength(50).HasDefaultValue("dd/MM/yyyy");
                entity.Property(e => e.NumberFormat).IsMaxLength(20).HasDefaultValue("0.00");
                entity.Property(e => e.EnablePrinting).HasDefaultValue(true);
                entity.Property(e => e.BrandingLogoUrl).IsMaxLength(500);
                entity.Property(e => e.BrandingColorPalette).IsMaxLength(500);
                entity.HasOne(hc => hc.Hospital).WithMany().HasForeignKey(hc => hc.HospitalId);
            });
            
            modelBuilder.Entity<PatientIdentifier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.IdentifierType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IdentifierValue).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IssuingAuthority).IsMaxLength(100);
                entity.Property(e => e.Notes).IsMaxLength(500);
                entity.HasOne(pi => pi.Patient).WithMany().HasForeignKey(pi => pi.PatientId);
            });
            
            modelBuilder.Entity<ClinicalAmendment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OriginalClinicalNoteId).IsRequired();
                entity.Property(e => e.AmendedBy).IsRequired();
                entity.Property(e => e.OriginalContent).IsColumnType("nvarchar(max)");
                entity.Property(e => e.AmendedContent).IsColumnType("nvarchar(max)");
                entity.Property(e => e.AmendmentDate).IsRequired();
                entity.Property(e => e.Reason).IsMaxLength(500);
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
                entity.Property(e => e.WardType).IsMaxLength(50);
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