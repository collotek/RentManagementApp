using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class MaintenanceRequest
    {
        public int Id { get; set; }
        
        public int UnitId { get; set; }
        
        public int TenantId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Priority { get; set; } = "medium"; // low, medium, high, urgent
        
        [StringLength(50)]
        public string Status { get; set; } = "pending"; // pending, assigned, in_progress, completed, cancelled
        
        public int? ContractorId { get; set; }
        
        public decimal? EstimatedCost { get; set; }
        
        public decimal? ActualCost { get; set; }
        
        public DateTime RequestDate { get; set; } = DateTime.Now;
        
        public DateTime? AssignedDate { get; set; }
        
        public DateTime? CompletedDate { get; set; }
        
        public DateTime? CompletionDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Unit Unit { get; set; } = null!;
        public virtual Tenant Tenant { get; set; } = null!;
        public virtual Contractor? Contractor { get; set; }
    }
}
