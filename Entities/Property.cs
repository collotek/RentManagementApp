using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Property
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string City { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string State { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string ZipCode { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string PropertyType { get; set; } = "Residential"; // Residential, Commercial, Mixed
        
        public int YearBuilt { get; set; }
        
        [StringLength(500)]
        public string Amenities { get; set; } = string.Empty; // Pool, Gym, Parking, etc.
        
        public int TotalUnits { get; set; }
        
        public int OccupiedUnits { get; set; }
        
        public decimal MinRent { get; set; }
        
        public decimal MaxRent { get; set; }
        
        public decimal EstimatedValue { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "active"; // active, maintenance, inactive
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
