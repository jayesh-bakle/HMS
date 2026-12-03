using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class Permission
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;  // e.g., "CreatePatient", "ReadPatient", "DeletePatient"
        
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;  // Description of the permission
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public Guid CreatedBy { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
        
        public Guid? UpdatedBy { get; set; }
        
        [MaxLength(50)]
        public string Status { get; set; } = "Active";  // Active, Inactive
    }
