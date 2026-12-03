using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class Admission
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        [Required]
        public Guid WardId { get; set; }

        [Required]
        public Guid DoctorId { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;

        public DateTime? DischargeDate { get; set; }

        [MaxLength(50)]
        public string AdmissionType { get; set; } = string.Empty;  // Emergency, Planned, Transfer

        [MaxLength(50)]
        public string Status { get; set; } = "Admitted";  // Admitted, Discharged, Transferred

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        // Navigation properties
        public virtual Patient Patient { get; set; }
        public virtual Ward Ward { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}