using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities
{
    public class HospitalConfiguration
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid HospitalId { get; set; }

        [MaxLength(100)]
        public string Language { get; set; } = "en-IN";  // en-IN, hi-IN, mr-IN

        [MaxLength(500)]
        public string TimeZone { get; set; } = "UTC";  // IANA timezone identifier

        [MaxLength(100)]
        public string Currency { get; set; } = "USD";  // ISO 4217 currency code

        [MaxLength(50)]
        public string NumberingSequence { get; set; } = "YYYYMMDD/NNN";  // Custom sequence pattern

        [MaxLength(100)]
        public string DateFormat { get; set; } = "dd/MM/yyyy";

        [MaxLength(100)]
        public string NumberFormat { get; set; } = "0.00";

        public bool EnablePrinting { get; set; } = true;

        [MaxLength(500)]
        public string BrandingLogoUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string BrandingColorPalette { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";  // Active, Inactive

        // Navigation properties
        public virtual Hospital Hospital { get; set; }
    }
}