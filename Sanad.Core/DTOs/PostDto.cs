using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class PostDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public string UserToken { get; set; } = null!;

        public string Content { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string ProfileImageUrl { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public string CreatedAtText { get; set; } = null!;
    }
}
