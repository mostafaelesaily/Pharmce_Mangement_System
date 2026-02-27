namespace pharmacy_management_system.Data.Models
{
    public class Sale
    {
        public int Id { get; set; }

        public string UserId { get; set; } 

        public virtual AppUser? User { get; set; } 

        public decimal TotalAmount { get; set; }

        public SaleStatus Status { get; set; } 
        public virtual ICollection<SaleItem>? SaleItems { get; set; }
    }

    public enum SaleStatus
    {
        Completed,
        Pending,
        Cancelled
    }
}
