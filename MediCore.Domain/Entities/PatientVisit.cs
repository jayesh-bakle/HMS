using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class PatientVisit
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }

        [Required]
        public DateTime VisitDate { get; set; }

        [MaxLength(100)]
        public string VisitType { get; set; } = string.Empty;  // OPD, IPD, Emergency, Follow-up

        public string? ChiefComplaint { get; set; }

        public string? VitalsRecorded { get; set; }

        public string? Diagnosis { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Completed";  // Completed, In-progress, Cancelled

        // Navigation properties
        public virtual Patient Patient { get; set; }
        public virtual Department Department { get; set; }
    }
}