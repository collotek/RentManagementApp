using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Contractor
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string ContactPerson { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string Specialty { get; set; } = string.Empty; // Plumbing, Electrical, HVAC, General
        
        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;
        
        public DateTime? InsuranceExpiry { get; set; }
        
        public int? AverageResponseTime { get; set; } // in hours
        
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
        
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        
        public decimal Rating { get; set; } = 0.0m; // 0.0 to 5.0
        
        public int TotalJobs { get; set; } = 0;
        
        [StringLength(50)]
        public string Status { get; set; } = "active"; // active, inactive, suspended
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    }
}
