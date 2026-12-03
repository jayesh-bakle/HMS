using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediCore.Domain.Entities;

namespace MediCore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity configuration for Patient.
/// </summary>
public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients", "patient");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.UHID)
            .HasMaxLength(20)
            .IsRequired()
            .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("IX_Patients_UHID") { IsUnique = true }));
        
        builder.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(e => e.MiddleName).HasMaxLength(100);
        builder.Property(e => e.LastName).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Gender).HasMaxLength(20);
        builder.Property(e => e.BloodGroup).HasMaxLength(20);
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.MobileNumber).HasMaxLength(20);
        builder.Property(e => e.AlternateMobile).HasMaxLength(20);
        builder.Property(e => e.EmergencyContact).HasMaxLength(500);
        builder.Property(e => e.Allergies).HasMaxLength(100);
        builder.Property(e => e.MedicalHistory).HasMaxLength(500);
        builder.Property(e => e.PreviousSurgeries).HasMaxLength(500);
        builder.Property(e => e.ExistingDiseases).HasMaxLength(500);
        builder.Property(e => e.ABHAID).HasMaxLength(50);
        builder.Property(e => e.PhotographUrl).HasMaxLength(500);
        
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(e => e.UpdatedAt).HasColumnType("timestamp with time zone");
        builder.Property(e => e.CreatedBy).HasMaxLength(100);
        builder.Property(e => e.UpdatedBy).HasMaxLength(100);
        
        // Indexes
        builder.HasIndex(e => e.MobileNumber).IsUnique(false);
        builder.HasIndex(e => e.ABHAID).IsUnique(false);
        
        // Soft delete filter (if needed)
        // builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
