using System.ComponentModel.DataAnnotations;
using pharmacy_management_system.Data.Models;

namespace pharmacy_management_system.Dtos
{
   public class GetLogsDto
    {
        public int id { get; set; }

        public string userId { get; set; }

        public string Action { get; set; }

        public string Detailes { get; set; }

        public DateTime DateTime { get; set; }
    }
   
    public class LogsActionDto
    {
        [Required]
        [MaxLength(450)]
        public string userId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Action { get; set; }
        [MaxLength(1000)]
        public string? Detailes { get; set; }

        public DateTime DateTime { get; set; }
    }
}
