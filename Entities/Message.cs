using System.ComponentModel.DataAnnotations;

namespace RentalManagementApp.Entities
{
    public class Message
    {
        public int Id { get; set; }
        
        public int SenderId { get; set; }
        
        public int RecipientId { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;
        
        public DateTime SentDate { get; set; } = DateTime.Now;
        
        public DateTime? ReadDate { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "sent"; // sent, delivered, read
        
        [StringLength(200)]
        public string? Subject { get; set; }
        
        public bool IsFromTenant { get; set; } = true;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUpdated { get; set; }
        
        // Navigation properties
        public virtual Tenant Sender { get; set; } = null!;
        public virtual Tenant Recipient { get; set; } = null!;
    }
}
