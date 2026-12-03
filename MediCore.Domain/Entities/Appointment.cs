using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class Appointment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        [Required]
        public Guid DoctorId { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Scheduled";  // Scheduled, Completed, Cancelled, NoShow

        [MaxLength(50)]
        public string Priority { get; set; } = "Normal";  // Normal, Urgent, Emergency

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        // Navigation properties
        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
        public virtual Department Department { get; set; }
    }
}