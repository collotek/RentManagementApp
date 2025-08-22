using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Unit
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string UnitNumber { get; set; } = string.Empty;
        
        public int PropertyId { get; set; }
        public int? CurrentTenantId { get; set; }

        [StringLength(100)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Type { get; set; } = "Apartment"; // Apartment, Studio, Townhouse, House
        
        [StringLength(500)]
        public string Features { get; set; } = string.Empty; // Balcony, Fireplace, Hardwood Floors, etc.
        
        public int Bedrooms { get; set; }
        
        public int Bathrooms { get; set; }
        
        public decimal SquareFootage { get; set; }
        
        public decimal MonthlyRent { get; set; }
        
        public decimal SecurityDeposit { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "available"; // available, occupied, maintenance, reserved
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Property Property { get; set; } = null!;
        public virtual Tenant? CurrentTenant { get; set; }
        public virtual ICollection<Lease> Leases { get; set; } = new List<Lease>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
