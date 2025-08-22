using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Document
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string FileName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string Type { get; set; } = string.Empty; // Lease, Insurance, Receipt, Inspection, Application, Tax
        
        [StringLength(50)]
        public string FileType { get; set; } = string.Empty; // PDF, JPG, DOC, etc.
        
        public long FileSize { get; set; } // in bytes
        
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        public int? PropertyId { get; set; }
        
        public int? UnitId { get; set; }
        
        public int? TenantId { get; set; }
        
        public DateTime? ExpirationDate { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "active"; // active, archived, expired
        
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
