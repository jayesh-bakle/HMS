using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public Guid EntityId { get; set; }
        
        [MaxLength(100)]
        public string EntityType { get; set; } = string.Empty;  // e.g., "Hospital", "User", "Role"
        
        public string Action { get; set; } = string.Empty;  // e.g., "Created", "Updated", "Deleted"
        
        [MaxLength(500)]
        public string Details { get; set; } = string.Empty;  // Details of the change
        
        public Guid PerformedBy { get; set; }  // User who performed the action
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public Guid? RelatedEntityId { get; set; }  // Optional: related entity ID
        
        public string IPAddress { get; set; } = string.Empty;  // IP address of the user
    }
