using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class PatientIdentifier
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string IdentifierType { get; set; } = string.Empty;  // UHID, ABHA, MRN, etc.

        [Required]
        [MaxLength(50)]
        public string IdentifierValue { get; set; } = string.Empty;  // The actual value

        [MaxLength(100)]
        public string IssuingAuthority { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";  // Active, Inactive, Deleted

        // Navigation properties
        public virtual Patient Patient { get; set; }
    }
}