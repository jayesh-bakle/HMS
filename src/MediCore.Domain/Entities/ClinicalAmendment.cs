using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class ClinicalAmendment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid OriginalClinicalNoteId { get; set; }

        [Required]
        public Guid AmendedBy { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string OriginalContent { get; set; } = string.Empty;  // The original content before amendment

        [Column(TypeName = "nvarchar(max)")]
        public string AmendedContent { get; set; } = string.Empty;  // The new content

        [Required]
        public DateTime AmendmentDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string Reason { get; set; } = string.Empty;  // Why the amendment was needed

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";  // Pending, Approved, Rejected

        public DateTime? ApprovedAt { get; set; }

        public Guid? ApprovedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ClinicalNote OriginalClinicalNote { get; set; }
    }
}