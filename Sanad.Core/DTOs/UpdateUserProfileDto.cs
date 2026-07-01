using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Sanad.Core.DTOs
{
    public class UpdateUserProfileDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }

        // الصورة اختيارية
        public IFormFile? ProfileImage { get; set; }

        //public string FullName { get; set; } = null!;

        //// الصورة اختيارية
        //public IFormFile? ProfileImage { get; set; }
        //public string FullName { get; set; } = null!;
        //public string PhoneNumber { get; set; } = null!;
        //public int Age { get; set; }
    }
}
