using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface ISpeechService
    {
        string RecognizeSpeechFromStream(Stream audioStream, string fileName);
    }
}
