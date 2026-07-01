using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Shared.Configurations
{
    public class AiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;

        public int MaxVideoSizeMb { get; set; }

        public int MaxDurationSeconds { get; set; }

        public int RequiredFps { get; set; }

        public int TimeoutSeconds { get; set; }
    }
}
