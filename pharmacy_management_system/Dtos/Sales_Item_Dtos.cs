using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using pharmacy_management_system.Data.Models;

namespace pharmacy_management_system.Dtos
{
   public class GetSalesItemDto
    {
        public int Id { get; set; }
        public int saleId { get; set; }

        public int DrugId { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
   
    public class SalesItemActionDto
    {
        [Required]
        public int saleId { get; set; }
        [Required]
        public int DrugId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        [Column(TypeName ="decimal(18.2)")]
        public decimal Price { get; set; }
    }
}
