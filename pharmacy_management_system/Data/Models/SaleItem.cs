namespace pharmacy_management_system.Data.Models
{
    public class SaleItem
    {
        public int Id { get; set; }

        public int saleId { get; set; }

        public virtual Sale? Sales {  get; set; }

        public int DrugId { get; set; }

        public virtual Drugs? Drugs { get; set; }
        
        public int Quantity { get; set;  }

        public decimal Price { get; set; }

    }
}
