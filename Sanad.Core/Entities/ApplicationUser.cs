using Microsoft.AspNetCore.Identity;

namespace Khazen.Domain.Entities.UsersModule
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Role { get; set; }


        //  Profile fields 
        //public int Age { get; set; }
        public string? ProfileImageUrl { get; set; }

    }
}