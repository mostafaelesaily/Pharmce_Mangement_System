using System.ComponentModel.DataAnnotations;

namespace pharmacy_management_system.Dtos
{

    public class UserDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string? phoneNumber { get; set; }
    }

  public class SignUpDto
    {
        [Required]
        [MaxLength(255)]
        public string userName {  get; set; }

        [Phone]
        [MaxLength(15)]
        public string? phone { get; set; }

        [EmailAddress]
        [Required]
        [MaxLength(300)]
        public string emailAddress { get; set; }

        [Required]
        [MinLength(6)]
        [MaxLength(255)]
        public string password { get; set; }
        

    }

    public class LoginDto
    {
        [EmailAddress]
        [Required]
        [MaxLength(300)]
        public string emailAddress { get; set; }

        [Required]
        [MinLength(6)]
        [MaxLength(255)]
        public string password { get; set; }

    }

    public class ChangePasswordDtos
    {
        [Required]
        [MaxLength(255)]
        [MinLength(6)]

        public string oldPassword { get; set; }
        [Required]
        [MaxLength(255)]
        [MinLength(6)]
        public string newPassword { get; set; }
    }

  
}
