using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Tenant
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string City { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string State { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string ZipCode { get; set; } = string.Empty;
        
        public DateTime? DateOfBirth { get; set; }
        
        [StringLength(50)]
        public string EmploymentStatus { get; set; } = "Employed"; // Employed, Self-Employed, Unemployed, Student
        
        public decimal? AnnualIncome { get; set; }
        
        public int? CreditScore { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; } = "active"; // active, inactive, notice
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual ICollection<Lease> Leases { get; set; } = new List<Lease>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
