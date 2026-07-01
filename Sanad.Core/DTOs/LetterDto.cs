using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class LetterDto
    {
        public int Id { get; set; }
        public string Letter { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
