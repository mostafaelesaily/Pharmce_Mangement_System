namespace pharmacy_management_system.Data.Models
{
    public class Drugs
    {
        public int id {  get; set; }

        public string name { get; set; }

        public string? description { get; set; }

        public int CategoryId { get; set; }

        public virtual Category? category { get; set; }

        public decimal price { get; set; }

        public int Stock {  get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpireDate { get; set; }

        public DateTime? UpdatedAt { get; set; }


        public string? ImagePath { get; set; }

        public virtual ICollection<SaleItem>? saleItems { get; set; }


    }
}
