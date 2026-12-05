using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class ClinicalNote
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        public Guid? AppointmentId { get; set; }

        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;  // e.g., "Initial Consultation", "Follow-up"

        [Column(TypeName = "nvarchar(max)")]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";  // Active, Finalized, Cancelled

        // Navigation properties
        public virtual Patient Patient { get; set; }
    }
}