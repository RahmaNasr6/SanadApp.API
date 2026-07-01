using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class AddMedicineDto
    {
        public string MedicineName { get; set; }

        public TimeOnly Time { get; set; }

        public string? Notes { get; set; }

        public List<string> Days { get; set; } = new();
    }
}
