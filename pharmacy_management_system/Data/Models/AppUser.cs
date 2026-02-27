using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace pharmacy_management_system.Data.Models
{
    [Index(nameof(Email),IsUnique =true)]
    public class AppUser :  IdentityUser
    {
        public virtual ICollection<Sale>? Sales { get; set; }
        public virtual ICollection<Log>? Logs { get; set; }

        public virtual ICollection<RefreshToken>? RefreshTokens { get; set; } = new List<RefreshToken>();   
    }
}
