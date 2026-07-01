using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Entities
{
    public class MedicineDay
    {
        public int Id { get; set; }

        public int MedicineId { get; set; }

        public string Day { get; set; } = string.Empty;

        public Medicine Medicine { get; set; }
    }
}
