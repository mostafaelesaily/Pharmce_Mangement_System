using System.ComponentModel.DataAnnotations;

namespace pharmacy_management_system.Dtos
{
  public class GetCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }

  public class CategoryActions
    {
        [Required]
        [MaxLength(200)]
        public string name { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }
    }
  
}
