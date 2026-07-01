using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Entities
{
    public class Medicine
    {
        public int Id { get; set; }

        public string MedicineName { get; set; }

        public TimeOnly Time { get; set; }

        public string? Notes { get; set; }

        public ICollection<MedicineDay> MedicineDays { get; set; }
            = new List<MedicineDay>();
    }
}
