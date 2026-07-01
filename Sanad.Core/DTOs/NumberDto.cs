using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class NumberDto
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
