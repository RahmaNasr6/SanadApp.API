using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Entities
{
    public class Letter
    {
        public int Id { get; set; }
        public string LetterChar { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
