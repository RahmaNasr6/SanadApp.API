using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class DeleteMedicineDto
    {
        public int Id { get; set; }

        public List<string> Days { get; set; } = new();
    }
}
