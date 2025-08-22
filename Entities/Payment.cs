using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        
        public int UnitId { get; set; }
        
        public int TenantId { get; set; }
        
        public int? LeaseId { get; set; }
        
        public decimal Amount { get; set; }
        
        public DateTime DueDate { get; set; }
        
        public DateTime? PaidDate { get; set; }
        
        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty; // Bank Transfer, Credit Card, Check, Cash
        
        [StringLength(50)]
        public string Status { get; set; } = "pending"; // pending, paid, overdue, late
        
        public int? DaysLate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Unit Unit { get; set; } = null!;
        public virtual Tenant Tenant { get; set; } = null!;
        public virtual Lease? Lease { get; set; }
    }
}
