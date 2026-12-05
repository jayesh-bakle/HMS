using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace MediCore.Domain.Entities
{
    public class RadiologyTest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        public bool IsActive { get; set; } = true;

        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class RadiologyOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        [Required]
        public Guid DoctorId { get; set; }

        public Guid? AppointmentId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Status { get; set; } = "Ordered";

        [MaxLength(50)]
        public string Priority { get; set; } = "Normal";

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UpdatedAt { get; set; }

        public virtual Patient? Patient { get; set; }
        public virtual Doctor? Doctor { get; set; }
        public virtual ICollection<RadiologyOrderItem> Items { get; set; } = new List<RadiologyOrderItem>();
    }

    public class RadiologyOrderItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid RadiologyOrderId { get; set; }

        [Required]
        public Guid RadiologyTestId { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public string? ResultValue { get; set; }

        public string? ResultText { get; set; }

        public bool IsAbnormal { get; set; }

        public DateTime? SampleCollectedAt { get; set; }

        public Guid? VerifiedBy { get; set; }

        public DateTime? VerifiedAt { get; set; }

        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual RadiologyOrder? RadiologyOrder { get; set; }
        public virtual RadiologyTest? RadiologyTest { get; set; }
    }
}
