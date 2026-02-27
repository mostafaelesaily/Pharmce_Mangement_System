using System.ComponentModel.DataAnnotations;

namespace pharmacy_management_system.Dtos
{
    public class GetDrugsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpireDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? ImagePath { get; set; }
    }

    public class DrugsActionDto
    {
        [Required]
        [MaxLength(300)]
        public string name { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        public DateTime ExpireDate { get; set; }


        public DateTime? UpdatedAt { get; set; }

        [MaxLength(500)]
        public string? ImagePath { get; set; }
    }
}
