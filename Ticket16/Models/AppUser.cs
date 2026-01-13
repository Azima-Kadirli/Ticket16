using Microsoft.AspNetCore.Identity;

namespace Ticket16.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
