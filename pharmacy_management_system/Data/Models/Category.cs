namespace pharmacy_management_system.Data.Models
{
    public class Category
    {
        public int id { get; set; }

        public string name { get; set; }

        public string? description { get; set; }

        public virtual ICollection<Drugs>? Drugs { get; set; } 
    }
}
