using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class WordDto
    {
        public int Id { get; set; }
        public string Word { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
