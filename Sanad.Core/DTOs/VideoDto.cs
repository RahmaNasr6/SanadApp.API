using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.DTOs
{
    public class VideoDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Video_Url { get; set; }

        public string Thumbnail_Url { get; set; }
    }
}
