using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // Payment, Maintenance, Lease, General
        
        [StringLength(50)]
        public string Priority { get; set; } = "normal"; // normal, medium, high, urgent
        
        [StringLength(50)]
        public string Status { get; set; } = "unread"; // unread, read, archived
        
        public int? PropertyId { get; set; }
        
        public int? UnitId { get; set; }
        
        public int? TenantId { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? ReadDate { get; set; }
        
        public DateTime? ArchivedDate { get; set; }
        
        // Navigation properties
        public virtual Property? Property { get; set; }
        public virtual Unit? Unit { get; set; }
        public virtual Tenant? Tenant { get; set; }
    }
}
