using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string Type { get; set; } = string.Empty; // Inspection, Lease Signing, Maintenance, Viewing
        
        public DateTime AppointmentDate { get; set; }
        
        public TimeSpan StartTime { get; set; }
        
        public TimeSpan EndTime { get; set; }
        
        public int? PropertyId { get; set; }
        
        public int? UnitId { get; set; }
        
        public int? TenantId { get; set; }
        
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Status { get; set; } = "scheduled"; // scheduled, completed, cancelled, rescheduled
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Property? Property { get; set; }
        public virtual Unit? Unit { get; set; }
        public virtual Tenant? Tenant { get; set; }
    }
}
