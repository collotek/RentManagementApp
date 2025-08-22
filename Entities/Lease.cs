using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Lease
    {
        public int Id { get; set; }
        
        public int UnitId { get; set; }
        
        public int TenantId { get; set; }
        
        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }
        
        public decimal MonthlyRent { get; set; }
        
        public decimal SecurityDeposit { get; set; }
        
        [StringLength(1000)]
        public string Terms { get; set; } = string.Empty; // Lease terms and conditions
        
        [StringLength(50)]
        public string Status { get; set; } = "active"; // active, expired, terminated, notice
        
        public DateTime? NoticeDate { get; set; }
        
        public DateTime? TerminationDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Unit Unit { get; set; } = null!;
        public virtual Tenant Tenant { get; set; } = null!;
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
