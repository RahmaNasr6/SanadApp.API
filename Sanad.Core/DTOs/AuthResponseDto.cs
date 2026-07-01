using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class AuthResponseDto
    {
        public string Message { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public DateTime? Expiration { get; set; }
        public bool IsAuthenticated { get; set; }
    }
}
