using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class UserProfileDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
       // public string PhoneNumber { get; set; } = null!;
        //public int Age { get; set; }
        public string Role { get; set; } = null!;
        public string? ProfileImageUrl { get; set; }
    }
}
