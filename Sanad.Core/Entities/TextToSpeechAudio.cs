using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Entities
{
    public class TextToSpeechAudio
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string AudioUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
