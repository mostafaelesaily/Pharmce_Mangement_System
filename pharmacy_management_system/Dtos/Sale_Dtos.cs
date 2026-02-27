
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using pharmacy_management_system.Data.Models;

namespace pharmacy_management_system.Dtos
{
  public class GetSaleDto
    {

        public int Id { get; set; }

        public string UserId { get; set; }

        public virtual AppUser? User { get; set; }

        public decimal TotalAmount { get; set; }

        public SaleStatus Status { get; set; }

        public virtual List<GetSalesItemDto>? SaleItems { get; set; } = new List<GetSalesItemDto>();


    }

  public class SaleActionDto
    {
        [Required]
        [MaxLength(450)]
        public string UserId { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        [Required]
        public SaleStatus Status { get; set; }

        public virtual List<SalesItemActionDto>? SaleItems { get; set; } = new List<SalesItemActionDto>();
    }
}